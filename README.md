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
