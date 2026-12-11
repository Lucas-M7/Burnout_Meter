# Roadmap: BurnoutMeter (MVP)

Aplicação web full stack que calcula um "Índice de Caos / Sobrevivência" (0 a 100) a partir dos dados do dia e recomenda a ordem/horário das atividades, com veredicto bem-humorado gerado por IA.

## Decisões de arquitetura

- **Monólito modular** com 4 projetos: `Domain`, `Application`, `Infrastructure`, `Api`, mais `Tests`.
- **Motor do Índice de Caos 100% no `Domain`**: funções puras, sem I/O, testadas com xUnit.
- **IA atrás de uma interface** (`IVerdictGenerator`). Se a IA falhar ou estourar o timeout, um veredicto estático de fallback é devolvido. O app nunca depende da IA para funcionar.
- **Sem autenticação no MVP**: `anonymousId` gerado no front e guardado no localStorage.
- **Monorepo**: `/backend`, `/frontend`, `/docs`, `docker-compose.yml` na raiz.

---

## Fase 0: Fundação do repositório [X]
**Entregas**
- Repo Git, `.gitignore` (dotnet + node), `.editorconfig`, `README` inicial
- Estrutura `/backend`, `/frontend`, `/docs`
- `docker-compose.yml` apenas com Postgres (volume nomeado, healthcheck, `.env.example`)
- Conventional Commits e branch `main` + branches de feature

**Conclusão:** `docker compose up -d db` sobe o Postgres saudável e a conexão funciona via `psql` no container.

## Fase 1: Esqueleto do backend [X]
**Entregas**
- Solution com `Domain`, `Application`, `Infrastructure`, `Api` e `Tests` (xUnit), referências corretas (Domain não depende de ninguém)
- Controllers, endpoint `/health`, OpenAPI/Swagger
- Configuração via `appsettings` + variáveis de ambiente, logging básico

**Conclusão:** `dotnet build` e `dotnet test` passam e `/health` responde 200.

## Fase 2: Motor do Índice de Caos (Domain, TDD) [X]
**Entregas**
- Contratos: `DailyCheckIn` (horas de sono, desgaste de trabalho, desgaste de deslocamento, compromissos fixos, blocos desejados), `ChaosResult` (índice 0–100, faixa/nível, fatores que mais pesaram)
- Regras documentadas em `/docs/chaos-formula.md` (pesos, limites, faixas: tranquilo, apertado, caos, sobrevivência)
- `ChaosCalculator` puro, com testes de borda (sono 0h, agenda lotada, dia vazio, valores inválidos)

**Conclusão:** cenários principais cobertos e resultados reproduzíveis (mesma entrada, mesma saída).
**Checkpoint:** sim, incluindo a fórmula final.

## Fase 3: Recomendador de ordem e horário (Domain)
**Entregas**
- `ActivityScheduler` determinístico: recebe compromissos fixos + blocos desejados + índice e devolve ordem/horário sugerido (regras como "treino só se sono ≥ X", "estudo no pico de energia", "dia caótico: reduz blocos opcionais")
- Testes de cenários

**Conclusão:** para entradas-exemplo, a agenda sugerida é coerente e não sobrepõe compromissos fixos.

## Fase 4: Persistência (EF Core + PostgreSQL)
**Entregas**
- Entidade `CheckIn` + resultado persistido (ou JSONB para o resultado, decisão na fase)
- `AppDbContext`, Fluent API, primeira migration, aplicação controlada via CLI
- Interface de repositório na `Application`, implementação na `Infrastructure`

**Conclusão:** salvar e ler um check-in via teste de integração (Testcontainers ou Postgres do compose).

## Fase 5: Casos de uso e API REST
**Entregas**
- Casos de uso: `CreateCheckIn` (calcula, agenda, salva), `GetHistory`, `GetCheckInById`
- Endpoints: `POST /api/checkins`, `GET /api/checkins?anonymousId=`, `GET /api/checkins/{id}`
- Validação de entrada, `ProblemDetails`, CORS para o front

**Conclusão:** fluxo completo via Swagger, sem IA ainda (veredicto placeholder).
**Checkpoint:** sim, incluindo o contrato JSON final dos endpoints.

## Fase 6: Integração de IA (veredicto bem-humorado)
**Entregas**
- Interface `IVerdictGenerator` na `Application`
- Implementação com HttpClient (ou `Microsoft.Extensions.AI`) para a Groq, chave via user-secrets/env
- Prompt versionado em arquivo, tom definido e saída restrita (veredicto curto + justificativa da ordem)
- Timeout, retry curto e **fallback estático**; log de falhas
- Teste com fake do gerador (IA real fora do CI)

**Conclusão:** o check-in retorna o veredicto da IA; sem a chave, retorna o fallback sem erro 500.


## Fase 7: Base do frontend
**Entregas**
- Next.js (App Router) + TypeScript + Tailwind + shadcn/ui
- Tema dark por padrão, layout base, tipografia
- Cliente da API tipado (espelhando o contrato da Fase 5), `NEXT_PUBLIC_API_URL`
- Geração e persistência do `anonymousId`

**Conclusão:** o front sobe e chama `/health` do backend sem erro de CORS.


## Fase 8: Telas do produto
**Entregas**
- Formulário do dia com validação e UX rápida
- Tela de resultado: medidor visual do índice, veredicto, linha do tempo da ordem recomendada, fatores principais
- Histórico dos últimos dias
- Card compartilhável (imagem via rota OG ou export)
- Estados de loading, erro e vazio

**Conclusão:** fluxo ponta a ponta local (front → API → Postgres → IA).
 Pode ser quebrada em 8A (formulário e resultado) e 8B (histórico e card).

## Fase 9: Dockerização completa
**Entregas**
- `Dockerfile` multi-stage da API (sdk → runtime, usuário não-root)
- `Dockerfile` do front (standalone output)
- `docker-compose.yml` completo: db + api + web, redes, healthchecks, `depends_on` com condição, `.env`
- Migrations aplicadas no startup do ambiente local (etapa dedicada)

**Conclusão:** `docker compose up --build` num clone limpo entrega o app funcional.


## Fase 10: CI com GitHub Actions
**Entregas**
- Workflow: restore, build, `dotnet test` (xUnit) e lint/build do front
- Cache de dependências, badge no README

**Conclusão:** pipeline verde no push e no PR.

## Fase 11: Deploy e finalização
**Entregas**
- Escolha do alvo (VPS pequena com Compose, ou front na Vercel + API/DB em PaaS)
- Variáveis de produção, HTTPS, CORS de produção, backup básico do banco
- README final (visão geral, GIF/screenshot, como rodar, arquitetura, decisões), licença, issues de backlog

**Conclusão:** URL pública funcionando e README pronto para divulgar.
**Checkpoint final:** resumo do projeto e backlog pós-MVP (autenticação, notificações, PWA).
