# BurnoutMeter: instruções para o Copilot

## Projeto
Web app que calcula um Índice de Caos (0-100) a partir de sono, trabalho, deslocamento,
compromissos e blocos desejados, recomenda a ordem das atividades e gera um veredicto
bem-humorado via IA. Monólito modular em .NET 10. Idioma do código: inglês. Mensagens de
validação do Domain e documentação: português do Brasil.

## Arquitetura (regras invioláveis)
- Projetos em backend/src: Domain, Application, Infrastructure, Api. Testes em
  backend/tests/BurnoutMeter.Tests (xUnit).
- Dependências: Domain não referencia nada; Application -> Domain;
  Infrastructure -> Application, Domain; Api -> Application, Infrastructure.
  Nenhum projeto de src referencia Api. Há testes de arquitetura que validam isso.
- Domain não usa nenhum pacote NuGet, nenhum I/O, nenhum DateTime.Now/UtcNow e nenhum Random.
- Controllers (nunca Minimal APIs).
- IA nunca entra no cálculo. O Índice de Caos e o ActivityScheduler são 100% determinísticos:
  mesma entrada, mesma saída.

## Convenções
- C# com nullable habilitado, file-scoped namespaces.
- Um tipo público por arquivo, nome do arquivo igual ao do tipo. Tipos privados/internos
  auxiliares podem ficar junto do tipo que os usa.
- Domain: tipos sealed e imutáveis, que validam no construtor e lançam
  DomainValidationException (mensagem em português). Cálculos em decimal (nunca double/float).
  Constantes em tipos dedicados (ex.: ChaosLimits), sem números mágicos.
- Application/Api: records para DTOs e contratos.
- Não criar interfaces, abstrações ou pacotes que o escopo não pediu. Interface só quando
  houver um consumidor real que precise dela.
- Versões de pacotes SOMENTE em backend/Directory.Packages.props (central package
  management). PackageReference sem Version.
- TreatWarningsAsErrors está ativo: não deixe warnings.
- Segredos nunca em arquivos versionados. appsettings.Development.json fica fora do Git.
- SOLID, Clean Code e DDD: classes coesas, nomes que revelam intenção, regras de negócio no
  Domain (não em controllers nem em infraestrutura). Evitar antipadrões (anemic model,
  god class, primitive obsession onde um tipo do domínio já existe).
  - Validações extensas ficam em métodos privados nomeados pela regra (ex.: EnsureNoOverlap). Evite
  construtores e métodos longos ou com aninhamento profundo.
- Tipos compartilhados entre módulos do Domain ficam em Domain/Common. Um módulo do Domain
  não referencia outro módulo.

## Comandos
- Build: dotnet build backend/BurnoutMeter.sln
- Testes: dotnet test backend/BurnoutMeter.sln
- O SDK é fixado por backend/global.json. Não altere global.json nem Directory.Build.props.

## Testes
- Todo comportamento novo vem com teste xUnit, em backend/tests/BurnoutMeter.Tests,
  espelhando a pasta do código (ex.: Domain/Chaos/).
- Regras de negócio: cobrir valores-limite (no limite, logo abaixo e logo acima) e, quando
  fizer sentido, propriedades (ex.: monotonicidade). Usar [Theory]/[InlineData].
- Testes determinísticos: sem Random, sem relógio, sem ordem dependente.
- Nunca altere código de produção apenas para fazer um teste passar. Se um teste revelar um
  bug real, descreva o problema em vez de contorná-lo.

## Commits e escopo
- Conventional Commits (feat, fix, test, refactor, docs, chore, ci), com escopo
  (domain, application, infrastructure, api, frontend, docs).
- Um commit por passo da tarefa, na ordem pedida, com a mensagem indicada na issue/prompt.
- Altere somente as pastas indicadas na tarefa. Não crie código fora do escopo pedido e não
  invente funcionalidades.
- Não faça merge, não altere a branch main e não mexa em .github/ nem em docs/ADR salvo
  pedido explícito.

## Quando trabalhar como agente de nuvem
- Antes de abrir o PR, rode build e testes da solution e inclua o resultado na descrição.
- Se faltar informação, se o roteiro for ambíguo ou se algo exigir decisão de arquitetura:
  pare, descreva o bloqueio na descrição do PR e entregue só o que está claro. Não improvise.
- Não adicione dependências, projetos, workflows ou arquivos de configuração por conta própria.