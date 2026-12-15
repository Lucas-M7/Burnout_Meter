---
name: Fase para o agente (Copilot)
about: Tarefa de uma fase do roadmap, executada pelo Copilot cloud agent
title: "feat: Fase N - <nome da fase>"
labels: ["fase", "agente"]
---

## Contexto
Fase N do BurnoutMeter: <resumo em 2-3 linhas, incluindo o que a fase NÃO faz>.
Siga o `.github/copilot-instructions.md`.

## Decisões já aprovadas
<lista curta das decisões que valem para esta fase (pesos, limites, formatos, etc.)>

## Escopo
- Pastas que podem ser alteradas: <ex.: backend/src/BurnoutMeter.Domain/Scheduling e backend/tests/BurnoutMeter.Tests/Domain/Scheduling>
- Fora do escopo: <ex.: Application, Api, Infrastructure, frontend, docs>

## Contratos
```csharp
// assinaturas aprovadas (tipos, propriedades, métodos), sem implementação
```

## Regras de negócio
<regras numeradas, com fórmulas, limites e exemplos numéricos de sanidade>

## Passos (um commit por passo, na ordem)
1. <tarefa> -> commit: `feat(domain): ...`
2. <tarefa> -> commit: `feat(domain): ...`
3. <tarefa> -> commit: `test(domain): ...`

## Critérios de aceite
- [ ] `dotnet build backend/BurnoutMeter.sln` sem warnings
- [ ] `dotnet test backend/BurnoutMeter.sln` verde (incluindo os testes anteriores)
- [ ] Domain sem nenhum `PackageReference`
- [ ] <comportamentos específicos e limites cobertos por teste>

## Se travar
Pare e descreva o bloqueio no PR. Não improvise, não adicione dependências e não altere
código de produção apenas para fazer um teste passar.