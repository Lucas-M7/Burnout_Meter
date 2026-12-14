<!--
COMO USAR ESTE TEMPLATE
1. Copie este arquivo para docs/adr/NNNN-titulo-em-kebab-case.md
   (NNNN = próximo número sequencial com 4 dígitos, ex.: 0001-usar-groq-como-provedor-de-ia.md).
2. Preencha as seções. Apague os comentários como este e as seções que não se aplicam,
   mas mantenha Contexto, Opções consideradas, Decisão e Consequências sempre.
3. Abra o ADR junto com o PR que implementa a decisão (ou antes, se a decisão precisa de revisão).
4. ADR aceito NÃO é editado para mudar a decisão. Se a decisão mudar, crie um novo ADR
   que a substitui e atualize só o campo "Status" do antigo ("Substituído por ADR-NNNN").
   Correções de typo e links quebrados são permitidas.

QUANDO ESCREVER UM ADR
Escreva quando a decisão for difícil de reverter, afetar mais de um módulo, introduzir
dependência ou tecnologia nova, ou quando alguém no futuro perguntaria "por que fizemos assim?".
Não escreva para detalhes de implementação locais e fáceis de mudar.
-->

# ADR-NNNN: Título curto no imperativo (ex.: "Usar Groq como provedor de IA")

- **Status:** Proposto | Aceito | Rejeitado | Obsoleto | Substituído por [ADR-NNNN](NNNN-titulo.md)
- **Data:** AAAA-MM-DD
- **Decisores:** @usuario-github (e outros envolvidos)
- **Fase/Módulo:** ex.: Fase 6 / Integração de IA
- **Relacionado a:** links para ADRs, issues, PRs ou trechos do ROADMAP (opcional)

## Contexto

Qual problema precisa ser resolvido e por que agora? Descreva o cenário, as restrições
(técnicas, de custo, de prazo, de aprendizado) e o que já existe no projeto.
Seja objetivo: quem lê daqui a seis meses não tem o contexto de hoje.

## Direcionadores da decisão

Critérios que importam para escolher, em ordem aproximada de prioridade.

- Ex.: custo zero no MVP
- Ex.: não pode comprometer o determinismo do Domain
- Ex.: facilidade de trocar de provedor no futuro

## Opções consideradas

1. **Opção A:** descrição curta
2. **Opção B:** descrição curta
3. **Opção C:** descrição curta (inclua "não fazer nada" quando for uma opção real)

## Decisão

Escolhemos a **Opção X**, porque (ligue a escolha aos direcionadores acima).

Detalhe o que será feito na prática: o que muda, onde fica no código, qual contrato
ou configuração passa a valer. Se houver uma regra a ser seguida daqui em diante,
escreva-a de forma imperativa.

## Consequências

**Positivas**
- ...

**Negativas / custos / dívidas aceitas**
- ...

**Riscos e como mitigar**
- ...

## Prós e contras das opções

### Opção A
- Bom, porque ...
- Ruim, porque ...

### Opção B
- Bom, porque ...
- Ruim, porque ...

### Opção C
- Bom, porque ...
- Ruim, porque ...

## Plano de validação (opcional)

Como saberemos que a decisão funcionou? Ex.: métricas, testes, critérios de revisão,
data para reavaliar.

## Referências (opcional)

- Links para documentação, artigos, benchmarks ou conversas que embasaram a decisão.