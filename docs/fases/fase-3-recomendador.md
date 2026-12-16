# Fase 3 - Recomendador de horário (ActivityScheduler)

> Fonte da verdade da Fase 3. Decisões D15 a D25 aprovadas pelo mantenedor.
> Se este documento e qualquer outra instrução divergirem, PARE e descreva o conflito
> no PR em vez de escolher um lado.

## 1. Objetivo e fronteiras

- **Entra:** módulo `Scheduling` no Domain (`backend/src/BurnoutMeter.Domain/Scheduling/`) e testes
  xUnit (`backend/tests/BurnoutMeter.Tests/Domain/Scheduling/`).
- **Não entra:** persistência (Fase 4), DTOs e controllers (Fase 5), texto de justificativa (Fase 6, IA).
- **Pureza:** sem pacotes NuGet, sem I/O, sem `DateTime`, sem `System.Random`. Mesma entrada, mesma agenda.
- **Independência do Índice de Caos:** o scheduler NÃO usa `ChaosCalculator` nem `ChaosResult`.
- **Scheduling não referencia Chaos:** DesiredBlockKind fica em Domain/Common (D24 revisada).
- **Discrepância assumida:** o Índice usa sono de referência fixo (480 min); o scheduler usa a janela
  real de acordado. Os "minutos livres" dos dois módulos podem diferir. Isso é intencional.
- O tempo é medido em **minutos desde 00:00**, intervalos semiabertos `[início, fim)`.

## 2. Decisões aprovadas

| # | Decisão |
|---|---|
| D15 | Janela de acordado dentro do mesmo dia (sem cruzar meia-noite). O sono fica fora do scheduler |
| D16 | Tempo em minutos desde 00:00 (`int`), `[início, fim)` |
| D17 | Início dos blocos em múltiplos de `GridMinutes` (default 15), duração livre |
| D18 | Buffer de 10 min entre itens e wind-down de 30 min antes de dormir, na política |
| D19 | Ordem de processamento: prioridade, tipo, duração, Id |
| D20 | Guloso por prioridade, sem backtracking (não garante ótimo global; documentado) |
| D21 | Tabela de afinidade `Kind x DayPart` na política |
| D22 | Bloco que não cabe não é dividido nem forçado: vai para `Unscheduled` |
| D23 | Conflitos na entrada são rejeitados com `DomainValidationException` |
| D24 | DesiredBlockKind movido para Domain/Common (shared kernel); Scheduling não depende de Chaos |
| D25 | Justificativa = só fatos estruturados (`PlacementFacts`); a redação é da IA na Fase 6 |

## 3. Estrutura de arquivos (um tipo público por arquivo)

```
backend/src/BurnoutMeter.Domain/Scheduling/
  SchedulingLimits.cs  TimeWindow.cs  BusyKind.cs  BusyInterval.cs
  BlockPriority.cs  SchedulableBlock.cs  ScheduleRequest.cs
  DayPart.cs  PlacementFacts.cs  ScheduledBlock.cs
  UnscheduledReason.cs  UnscheduledBlock.cs  ScheduleSummary.cs  ScheduleResult.cs
  DayPartBoundaries.cs  AffinityTable.cs  SchedulingPolicy.cs  ActivityScheduler.cs

backend/tests/BurnoutMeter.Tests/Domain/Scheduling/
  SchedulingTestHelpers.cs        (helper de teste: Hm(h, m) => minutos)
  TimeWindowTests.cs  ScheduleRequestValidationTests.cs  ScheduleResultTests.cs
  SchedulingPolicyTests.cs  ActivitySchedulerPlacementTests.cs
  ActivitySchedulerBoundaryTests.cs  ActivitySchedulerOrderingTests.cs
  ActivitySchedulerPropertyTests.cs
```

## 4. Contratos

Namespace `BurnoutMeter.Domain.Scheduling`. Todos os tipos `sealed`, imutáveis, validando no construtor
com `DomainValidationException` (mensagem em português). Argumentos nulos e elementos nulos de lista também
lançam `DomainValidationException`. Listas recebidas são copiadas para coleções somente leitura internas.
Enums: valores precisam ser definidos (`Enum.IsDefined`).

### 4.1 Limites

`SchedulingLimits` (static, constantes públicas): `MinutesPerDay = 1440`, `MinAwakeMinutes = 60`,
`MaxBlocks = 10`, `MaxBusyIntervals = 30`, `MaxIdLength = 40`, `MaxLabelLength = 80`.

### 4.2 Entrada

```csharp
TimeWindow(int StartMinute, int EndMinute)   // 0 <= Start < End <= 1440
    int DurationMinutes                       // End - Start
    bool Overlaps(TimeWindow other)           // Start < other.End && other.Start < End (encostar NÃO é sobrepor)
    bool Contains(TimeWindow other)           // Start <= other.Start && other.End <= End
    // igualdade por valor

enum BusyKind { Work, Commute, Commitment }
BusyInterval(BusyKind Kind, string Label, TimeWindow Window)   // Label: trim, não vazio, <= 80

enum BlockPriority { Low, Normal, High }
SchedulableBlock(string Id, DesiredBlockKind Kind, int DurationMinutes, BlockPriority Priority)
    // Id: trim, não vazio, <= 40; DurationMinutes 1..1440

ScheduleRequest(TimeWindow AwakeWindow, IReadOnlyList<BusyInterval> Busy, IReadOnlyList<SchedulableBlock> Blocks)
```

`DesiredBlockKind` vem de `BurnoutMeter.Domain.Common` (Study, Workout, Other).

Invariantes de `ScheduleRequest`:
- `AwakeWindow.DurationMinutes >= 60`.
- No máximo 30 intervalos ocupados e 10 blocos.
- Todo `BusyInterval.Window` está contido em `AwakeWindow` (`Contains`).
- Intervalos ocupados não se sobrepõem entre si (encostar é permitido).
- `Id` dos blocos é único, comparação ordinal (diferencia maiúsculas de minúsculas).

### 4.3 Saída

```csharp
enum DayPart { Morning, Afternoon, Evening, Night }

PlacementFacts(DayPart DayPart, bool InPreferredDayPart, int AffinityScore,
               int MinutesFromWake, int MinutesToBedtime)     // AffinityScore 0..100; minutos >= 0

ScheduledBlock(string BlockId, DesiredBlockKind Kind, TimeWindow Window,
               int PlacementRank, PlacementFacts Facts)       // PlacementRank >= 1

enum UnscheduledReason { NoSlotAvailable }
UnscheduledBlock(string BlockId, DesiredBlockKind Kind, int DurationMinutes, UnscheduledReason Reason)

ScheduleSummary(int ScheduledMinutes, int UnscheduledMinutes,
                int RemainingFreeMinutes, int LongestFreeWindowMinutes)   // todos 0..1440

ScheduleResult(IReadOnlyList<ScheduledBlock> Scheduled,
               IReadOnlyList<UnscheduledBlock> Unscheduled,
               IReadOnlyList<TimeWindow> RemainingFreeWindows,
               ScheduleSummary Summary)
```

Invariantes de `ScheduleResult`: `Scheduled` ordenado por `Window.StartMinute` crescente e sem sobreposição;
`RemainingFreeWindows` ordenada e sem sobreposição; `BlockId` único considerando `Scheduled` + `Unscheduled`.

### 4.4 Política e agendador

```csharp
DayPartBoundaries(int AfternoonFrom, int EveningFrom, int NightFrom)
    // 0 < AfternoonFrom < EveningFrom < NightFrom < 1440, estritamente crescentes
    DayPart Classify(int minute)   // 0..1439; < AfternoonFrom => Morning; < EveningFrom => Afternoon;
                                   // < NightFrom => Evening; senão Night. Fora de 0..1439 => exceção

AffinityTable(IReadOnlyDictionary<(DesiredBlockKind Kind, DayPart Part), int> scores)
    // precisa conter exatamente as 12 combinações; valores 0..100
    int Get(DesiredBlockKind kind, DayPart part)

SchedulingPolicy(int GridMinutes, int BufferMinutes, int WindDownMinutes,
                 DayPartBoundaries DayParts, AffinityTable Affinities,
                 IReadOnlyList<DesiredBlockKind> KindOrder)
    // GridMinutes 1..60; BufferMinutes 0..120; WindDownMinutes 0..240;
    // KindOrder contém cada DesiredBlockKind exatamente uma vez
    static SchedulingPolicy Default { get; }

ActivityScheduler(SchedulingPolicy policy)          // policy nula => DomainValidationException
    ScheduleResult Schedule(ScheduleRequest request) // request nulo => DomainValidationException
```

Construtor com parâmetros nomeados (testes criam políticas alternativas).

## 5. Política Default

- `GridMinutes = 15`, `BufferMinutes = 10`, `WindDownMinutes = 30`
- `DayPartBoundaries`: `AfternoonFrom = 720` (12:00), `EveningFrom = 1080` (18:00), `NightFrom = 1320` (22:00)
- `KindOrder`: Study, Workout, Other
- Afinidades (Morning / Afternoon / Evening / Night):
  - Study: 100 / 60 / 70 / 30
  - Workout: 80 / 60 / 100 / 20
  - Other: 50 / 50 / 50 / 50

## 6. Algoritmo (guloso, determinístico, sem backtracking)

1. **Ordem de processamento** dos blocos (ordem total, o `Id` é único):
   `Priority` decrescente (High > Normal > Low), depois índice do `Kind` em `KindOrder` crescente,
   depois `DurationMinutes` decrescente, depois `Id` ordinal crescente.
   A ordem das listas de entrada NÃO influencia o resultado.
2. Mantenha o conjunto `ocupado` = intervalos ocupados da entrada + blocos já posicionados.
3. Para cada bloco, na ordem acima, gere os **candidatos**: inícios `s` tais que
   - `s` é múltiplo de `GridMinutes` (minutos absolutos do dia) e `s >= AwakeWindow.StartMinute`;
   - `e = s + duração` e `e <= AwakeWindow.EndMinute - WindDownMinutes`;
   - para todo `o` em `ocupado`: `e + BufferMinutes <= o.StartMinute` OU `s >= o.EndMinute + BufferMinutes`
     (o buffer NÃO se aplica ao início da janela de acordado; no fim vale o wind-down).
4. **Escolha:** para cada candidato, `afinidade = Get(Kind, Classify((s + e) / 2))` (divisão inteira, ponto médio).
   Escolha a maior afinidade; empate resolve para o **menor `s`**.
5. Sem candidato: o bloco vai para `Unscheduled` com `NoSlotAvailable`. Não divide, não força e não
   reposiciona blocos já posicionados.
6. **Resultado:**
   - `Scheduled` ordenado por início; `Unscheduled` na ordem de processamento.
   - `PlacementRank` = posição (base 1) do bloco na ordem de processamento entre TODOS os blocos.
   - `PlacementFacts`: `DayPart` = classificação do ponto médio; `AffinityScore` = afinidade escolhida;
     `InPreferredDayPart` = a afinidade escolhida é igual à maior afinidade do `Kind` na tabela;
     `MinutesFromWake` = `s - Awake.Start`; `MinutesToBedtime` = `Awake.End - e`.
   - `RemainingFreeWindows` = janela de acordado menos (ocupados + posicionados), com janelas contíguas
     unidas e ordenadas (sem aplicar buffers: são janelas brutas).
   - `Summary`: `ScheduledMinutes` e `UnscheduledMinutes` somam as durações; `RemainingFreeMinutes` soma
     `RemainingFreeWindows`; `LongestFreeWindowMinutes` é a maior (0 se não houver).

## 7. Exemplo de sanidade (política Default)

Acordado 06:00-22:30 (360-1350). Ocupado: deslocamento 06:30-07:00 (390-420), trabalho 07:00-17:00
(420-1020), deslocamento 17:00-17:30 (1020-1050), jantar 19:30-20:00 (1170-1200).
Blocos: `study-1` (Study, 90 min, Normal) e `workout-1` (Workout, 60 min, Normal).

Resultado esperado:
- `study-1`: 17:45-19:15 (1065-1155), rank 1, DayPart Evening, afinidade 70, `InPreferredDayPart` false,
  MinutesFromWake 705, MinutesToBedtime 195.
- `workout-1`: 20:15-21:15 (1215-1275), rank 2, DayPart Evening, afinidade 100, `InPreferredDayPart` true,
  MinutesFromWake 855, MinutesToBedtime 75.
- `Unscheduled` vazio.
- `RemainingFreeWindows`: 360-390, 1050-1065, 1155-1170, 1200-1215, 1275-1350.
- `Summary`: Scheduled 150, Unscheduled 0, RemainingFree 150, LongestFreeWindow 75.

Outros exemplos (política Default, janela 06:00-22:30, sem ocupados):
- Study 60 min => 06:00-07:00 (360-420), afinidade 100 (Morning).
- Workout 60 min => 17:30-18:30 (1050-1110), afinidade 100 (Evening, ponto médio 18:00).

## 8. Propriedades e testes exigidos

Use `[Theory]`/`[InlineData]` quando fizer sentido. Sem `System.Random`, sem relógio. Um helper de teste
`Hm(int h, int m)` (em `SchedulingTestHelpers.cs`) converte hora em minutos.

**Validação de entrada** (`TimeWindowTests`, `ScheduleRequestValidationTests`)
- Válidos nos limites: janela acordado de exatamente 60 min; ocupados encostando na borda da janela e entre
  si; 10 blocos; 30 ocupados; `Id` com 40 chars; `Label` com 80 chars.
- Inválidos logo fora: acordado de 59 min; ocupado 1 min fora da janela (início e fim); sobreposição de 1 min;
  `Id` duplicado ("a" e "A" são distintos e devem ser aceitos); 11 blocos; 31 ocupados; `Id` vazio/espaços/41 chars;
  duração 0 e 1441; enums inválidos via cast; listas nulas e elementos nulos.
- `TimeWindow`: Start -1, End 1441, Start == End, Start > End; `Overlaps` (encostar é false) e `Contains`.
- Imutabilidade: alterar a lista original depois de criar o `ScheduleRequest` não muda o objeto.

**Resultado e política** (`ScheduleResultTests`, `SchedulingPolicyTests`)
- Cada violação das invariantes de `ScheduleResult` e dos tipos de saída.
- `Default` válido com os valores da seção 5; grade 0 e 61; buffer -1 e 121; wind-down -1 e 241;
  `KindOrder` com repetição ou faltando; `DayPartBoundaries` iguais, decrescentes, 0 e 1440;
  `AffinityTable` incompleta e valor 101; `Classify` em 0, 719, 720, 1079, 1080, 1319, 1320, 1439
  e -1/1440 lançando.

**Posicionamento** (`ActivitySchedulerPlacementTests`)
- O exemplo de sanidade completo (seção 7), campo a campo, e os dois exemplos simples.
- Sem blocos: `Scheduled` e `Unscheduled` vazios, `RemainingFreeWindows` = janela inteira menos ocupados.
- Bloco maior que qualquer janela => `Unscheduled` com `NoSlotAvailable`.
- Determinismo: mesma entrada duas vezes => resultados com os mesmos valores.
- `InPreferredDayPart` verdadeiro e falso; início sempre na grade.

**Limites** (`ActivitySchedulerBoundaryTests`) com política custom `Grid 5, Buffer 10, WindDown 30` e `DayParts`/`Affinities` do Default
- Encaixe exato entre ocupados: acordado 360-1350; ocupado A 360-600 e ocupado B 720-1350. Bloco de 100 min
  cabe em 610-710 (gap de 120 = 100 + 2 x buffer). Bloco de 101 min => `Unscheduled`.
- Wind-down: acordado 360-1350; ocupado 360-1000. Bloco de 310 min cabe em 1010-1320; 311 min => `Unscheduled`.
- Buffer não vale na borda inicial: sem ocupados, o primeiro candidato pode começar em `AwakeWindow.StartMinute`.
- Acordado não alinhado à grade (ex.: 06:10): o primeiro início é o próximo múltiplo da grade.
- Dia lotado: nenhum espaço => todos `Unscheduled`, `RemainingFreeMinutes` coerente.
- Buffer 0: itens podem encostar. Grade 1: qualquer minuto.

**Ordenação e desempate** (`ActivitySchedulerOrderingTests`)
- Prioridade High é processada antes de Normal e Low; depois `KindOrder`; depois duração maior; depois `Id`.
- Disputa por um único espaço: acordado 360-1350, ocupado trabalho 360-1230, dois blocos de 60 min
  (um `Other` High e um `Study` Normal): só um cabe; o High é posicionado e o Study vai para `Unscheduled`.
- Empate de afinidade resolve para o menor início.
- Invariância à ordem das listas de entrada (inverter e rotacionar `Busy` e `Blocks`).

**Propriedades** (`ActivitySchedulerPropertyTests`)
- Cenários gerados por um gerador pseudoaleatório DETERMINÍSTICO próprio (xorshift com seed fixa, definido
  no teste; proibido `System.Random`), cerca de 200 cenários válidos.
- Em todo cenário: nada sobrepõe (ocupados x posicionados e posicionados entre si); buffers respeitados
  (exceto na borda inicial); wind-down respeitado; todo início na grade; `Scheduled + Unscheduled` é uma
  partição exata dos blocos de entrada; `Summary` consistente com as listas; resultado idêntico ao rodar duas
  vezes e com listas embaralhadas deterministicamente.
- Estabilidade: adicionar um bloco com prioridade ESTRITAMENTE menor que a de X não altera a posição de X nem a
  de qualquer bloco processado antes dele.

## 9. Passos de implementação (um commit por passo, na ordem)

| # | Conteúdo | Commit |
|---|---|---|
| 1 | `SchedulingLimits`, `TimeWindow`, `BusyKind`, `BusyInterval`, `BlockPriority`, `SchedulableBlock`, `ScheduleRequest` + `SchedulingTestHelpers`, `TimeWindowTests`, `ScheduleRequestValidationTests` | `feat(domain): add scheduling request types with validation` |
| 2 | `DayPart`, `PlacementFacts`, `ScheduledBlock`, `UnscheduledReason`, `UnscheduledBlock`, `ScheduleSummary`, `ScheduleResult` + `ScheduleResultTests` | `feat(domain): add scheduling result types` |
| 3 | `DayPartBoundaries`, `AffinityTable`, `SchedulingPolicy` (com `Default`) + `SchedulingPolicyTests` | `feat(domain): add scheduling policy with default values` |
| 4 | `ActivityScheduler` + `ActivitySchedulerPlacementTests` | `feat(domain): add deterministic activity scheduler` |
| 5 | `ActivitySchedulerBoundaryTests` e `ActivitySchedulerOrderingTests` | `test(domain): cover scheduler boundaries and ordering` |
| 6 | `ActivitySchedulerPropertyTests` | `test(domain): add scheduler property tests` |

Passos 5 e 6 não alteram código de produção, salvo bug real: nesse caso, PARE e descreva o problema no PR.
O ROADMAP é atualizado manualmente pelo mantenedor depois do merge.

## 10. Critérios de aceite

- `dotnet build backend/BurnoutMeter.sln` sem warnings e `dotnet test backend/BurnoutMeter.sln` verde
  (os 129 testes anteriores continuam passando).
- `BurnoutMeter.Domain` sem nenhum `PackageReference`; sem `DateTime`, `Random` ou I/O em `Scheduling`.
- `Scheduling` não referencia o namespace `Chaos`.
- Exemplo de sanidade (seção 7) reproduzido exatamente.
- Um commit por passo, com as mensagens da seção 9.

## 11. Fora do escopo

Persistência, DTOs, controllers, qualquer chamada de IA, turnos que cruzam a meia-noite, divisão de blocos,
backtracking, uso do Índice de Caos dentro do scheduler.