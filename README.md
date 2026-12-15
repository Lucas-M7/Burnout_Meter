# BurnoutMeter 🔥

> O termômetro de caos da sua rotina. Informe como foi sua noite e como está o dia, e descubra se você vai sobreviver, com veredicto.

![status](https://img.shields.io/badge/status-em%20constru%C3%A7%C3%A3o-orange)

## O que é

O BurnoutMeter é uma aplicação web que calcula um **Índice de Caos / Sobrevivência (0 a 100)** a partir de dados rápidos do seu dia: horas de sono, desgaste do trabalho e do deslocamento, compromissos fixos e blocos desejados (estudo, treino).

Com base nisso, ele:

- calcula o índice de forma **determinística** (sem IA na matemática);
- recomenda a **melhor ordem e horário** das atividades;
- gera um **veredicto bem-humorado** com IA, com fallback caso a IA falhe.

## Stack

| Camada | Tecnologia |
|---|---|
| Backend | .NET 10, C#, Entity Framework Core, Controllers |
| Banco de dados | PostgreSQL (Docker) |
| IA | Groq (free tier), atrás de uma interface desacoplada |
| Frontend | Next.js (App Router), TypeScript, Tailwind CSS, shadcn/ui |
| DevOps | Docker, Docker Compose, GitHub Actions |

## Arquitetura

Monólito modular com Clean Architecture enxuta:

```
backend/
├── Domain          # regras de negócio puras (índice de caos, agendador)
├── Application     # casos de uso e interfaces
├── Infrastructure  # EF Core, PostgreSQL, cliente de IA
├── Api             # controllers, validação, configuração
└── Tests           # xUnit
```

## Estrutura do repositório

```
burnoutmeter/
├── backend/
├── frontend/
├── docs/            # roadmap e documentação (ROADMAP.md)
├── docker-compose.yml
└── .env.example
```

## Como rodar (por enquanto, só o banco)

Pré-requisitos: Docker e Docker Compose.

```bash
cp .env.example .env        # ajuste a senha do banco
docker compose up -d db
docker compose ps           # o serviço "db" deve aparecer como healthy
```

Testar a conexão:

```bash
docker compose exec db psql -U burnout -d burnoutmeter -c "select 1;"
```

Para parar:

```bash
docker compose down         # mantém os dados (volume)
docker compose down -v      # apaga os dados
```

## Roadmap

O plano completo, dividido em fases, está em [docs/ROADMAP.md](docs/ROADMAP.md).

- [x] Fase 0: Fundação do repositório
- [x] Fase 1: Esqueleto do backend
- [x] Fase 2: Motor do Índice de Caos
- [ ] Fase 3: Recomendador de ordem e horário
- [ ] Fase 4: Persistência
- [ ] Fase 5: Casos de uso e API REST
- [ ] Fase 6: Integração de IA
- [ ] Fase 7: Base do frontend
- [ ] Fase 8: Telas do produto
- [ ] Fase 9: Dockerização completa
- [ ] Fase 10: CI com GitHub Actions
- [ ] Fase 11: Deploy e finalização

## Convenções

- Commits seguem [Conventional Commits](https://www.conventionalcommits.org/pt-br/) (`feat:`, `fix:`, `chore:`, `docs:`...).
- `main` sempre estável; trabalho em branches `feat/...`.

## Status

🚧 Em construção. Esse README será expandido na fase final com screenshots, instruções completas e decisões de arquitetura.

## Contribuindo

Contribuições são bem-vindas: correções, testes, documentação e melhorias. Este guia explica
como rodar o projeto, qual fluxo seguir e quais regras de arquitetura valem aqui.

### Antes de começar

- Para mudanças pequenas (typo, teste, doc), abra o PR direto.
- Para mudanças maiores (novo módulo, mudança de contrato, nova dependência), abra uma
  **issue** primeiro para alinharmos a abordagem antes de você investir tempo.
- Decisões de arquitetura são registradas como **ADR** (veja abaixo).

### Pré-requisitos

- Git
- .NET SDK **10.0.401** (fixado em `backend/global.json`)
- Docker e Docker Compose (o PostgreSQL roda em container, sem instalação local)
- Node.js LTS (apenas quando o frontend for iniciado; hoje `/frontend` está vazio)

### Rodando localmente

```bash
# 1. Fork e clone
git clone https://github.com/<seu-usuario>/Burnout_Meter.git
cd Burnout_Meter

# 2. Variáveis de ambiente (o .env fica fora do Git)
cp .env.example .env        # edite POSTGRES_PASSWORD

# 3. Banco de dados
docker compose up -d db

# 4. Build e testes
dotnet build backend/BurnoutMeter.sln
dotnet test backend/BurnoutMeter.sln

# 5. API (http://localhost:5080)
dotnet run --project backend/src/BurnoutMeter.Api
curl http://localhost:5080/health
```

Configuração local da API: copie o `appsettings.Development.json.example` de
`BurnoutMeter.Api` para `appsettings.Development.json` (fora do Git). Segredos, como chaves de
IA, vão em `dotnet user-secrets`, nunca no repositório.

### Fluxo de contribuição

1. Faça um fork e crie uma branch a partir da `main` atualizada:
   `feat/descricao-curta`, `fix/descricao-curta`, `docs/descricao-curta`,
   `test/...` ou `refactor/...`.
2. Faça commits pequenos e focados, no padrão
   [Conventional Commits](https://www.conventionalcommits.org/pt-br/):
   `feat(domain): add chaos calculator`, `fix(api): return 400 on invalid input`,
   `docs: add ADR template`.
   Escopos usuais: `domain`, `application`, `infrastructure`, `api`, `frontend`, `docs`, `ci`.
3. Antes de abrir o PR, rode `dotnet build` e `dotnet test` na solution. Os dois precisam
   passar, e o build não pode ter warnings (`TreatWarningsAsErrors` está ligado).
4. Abra o PR contra a `main` com título em Conventional Commits e descrição com:
   resumo, o que muda, como testar e o que ficou fora do escopo.
5. A `main` é estável e recebe merge via Pull Request (**merge commit**). Aguarde a revisão e
   responda aos comentários com novos commits na mesma branch.

### Regras de arquitetura

O projeto é um monólito modular (`Domain`, `Application`, `Infrastructure`, `Api`, `Tests`).
PRs que violarem estas regras serão pedidos para ajuste:

- **Domain sem dependências:** nenhum pacote NuGet, nenhum I/O, nenhum `DateTime.Now` ou
  `Random` implícito. Há testes de arquitetura que validam o grafo de referências.
- **Determinismo:** o Índice de Caos e o `ActivityScheduler` são 100% determinísticos. Mesma
  entrada, mesma saída. Cálculos usam `decimal`.
- **IA fora da matemática:** a IA só gera o veredicto e a justificativa da ordem, atrás de
  `IVerdictGenerator`, com fallback estático. Ela nunca entra no cálculo.
- **Controllers** (não Minimal APIs) na camada Api. Contratos HTTP ficam em `Contracts/`.
- **Um tipo público por arquivo**, com o nome do arquivo igual ao do tipo.
- **Dependências centralizadas:** versões de pacotes ficam em `Directory.Packages.props`;
  o `PackageReference` nos projetos não leva `Version`.
- **Sem segredos no Git:** `.env`, `appsettings.Development.json` e chaves de API ficam fora.

### Testes

- Todo comportamento novo vem com teste xUnit.
- Regras de negócio devem cobrir valores-limite e, quando fizer sentido, propriedades
  (ex.: monotonicidade).
- Corrigiu um bug? Escreva primeiro o teste que o reproduz.

### Decisões de arquitetura (ADR)

Mudanças que afetam a arquitetura (nova tecnologia, nova dependência, mudança de contrato entre
camadas, troca de provedor) precisam de um **ADR**.

1. Copie [`docs/adr/0000-template.md`](docs/adr/0000-template.md) para
   `docs/adr/NNNN-titulo-em-kebab-case.md`, usando o próximo número sequencial.
2. Preencha contexto, opções consideradas, decisão e consequências.
3. Inclua o ADR no mesmo PR da mudança, ou abra um PR só com o ADR para discutir antes.
4. Um ADR aceito não é reescrito: se a decisão mudar, crie um novo ADR que o substitui e
   atualize apenas o status do antigo.

### Checklist do PR

- [ ] Build e testes passando, sem warnings
- [ ] Commits no padrão Conventional Commits
- [ ] Regras de arquitetura respeitadas (Domain puro, IA fora da matemática)
- [ ] Testes novos ou atualizados
- [ ] Documentação atualizada (README, ROADMAP ou ADR, se aplicável)
- [ ] Nenhum segredo ou arquivo local (`.env`, `bin/`, `obj/`) no diff

### Conduta

Seja respeitoso e construtivo em issues e PRs. Críticas são sobre o código, não sobre as pessoas.

## Licença

Distribuído sob a licença [MIT](LICENSE).

Ao contribuir, você concorda que sua contribuição será licenciada sob os mesmos termos.