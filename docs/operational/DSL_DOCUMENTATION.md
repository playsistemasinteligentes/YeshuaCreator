# Documentacao declarativa e descoberta de operacoes

Atualização de 15/12/2026: cobertura da Clínica e preparação conjunta de fichas/fontes em [KNOWLEDGE_PREPARATION.md](KNOWLEDGE_PREPARATION.md). Os resultados abaixo são da primeira entrega.

## Resultado da primeira entrega (commit 6972777b0)

Implementado na Engine, no catalogo compartilhado e no MCP unificado, com a
Clinica como piloto. Nenhum acesso a banco, migration, agendamento real ou
deploy fez parte desta validacao.

| Verificacao | Resultado |
| --- | --- |
| Engine: documentacao, contratos e configuracoes standard, em Release | 21 testes aprovados |
| Central: descoberta documentada, catalogo, transporte e contrato nativo | 26 testes aprovados |
| MCP unificado: ferramentas de negocio e contrato de saida | 2 testes aprovados |
| Projecao do catalogo pelo script existente | 7 aprovados; 3 ignorados no Windows |
| Build do Studio Clinica em Release e exportacao offline da DSL | Aprovados |
| Build da API Clinica em pasta isolada e exportacao HTTP offline | Aprovados |
| Repeticao da exportacao nativa | Conteudo identico byte a byte |
| Comparacao do contrato nativo projetado com o pacote do MCP | Identicos |

Os testes conferem tambem nomes JSON reais, parametros aninhados, formatos,
opcoes com ID/rotulo, referencias invalidas, parametro documental inexistente,
rejeicao de preenchimentos dinamicos antes da execucao e ausencia de avaliacao
documental no caminho normal. O seletor inativo de parametros passou no ensaio
de 10 mil chamadas sem alocacao de um objeto por campo; isso nao substitui um
benchmark completo do runner.

O pacote da Clinica passou de 283 para 294 operacoes, com cinco operacoes
documentadas no piloto. As onze adicionais ja existiam na API e estavam ausentes
do artefato anterior. O conteudo normalizado em UTF-8/LF passou de 727.636 para 921.560 bytes;
esse aumento inclui o inventario atualizado, formatos e documentacao de campos.
As declaracoes exportadas em Debug e Release conferem entre si.

SHA-256 da exportacao HTTP nativa repetida:
`361a8477bb6ee4bcb44a0d93b621316b5d9e00d131340db226bec7dc5a43ceae`.

O teste do pacote real encontra previsao e confirmacao com `repetir consultas`,
confere as operacoes referenciadas, os valores 7/14, os exemplos de horario sem
segundos, a origem do modelo/versao e as instrucoes de revisao/idempotencia.
Ainda falta observar um agente novo conduzindo o pedido inteiro com usuario e
banco reais apos uma publicacao autorizada. Nao declarar esse aceite funcional
concluido pelos testes de descoberta e contrato.

## Plano consolidado

O escopo posterior de navegacao e correlacao tipada, aprovado em 15/12/2026,
esta descrito em [DSL_CORRELATION.md](DSL_CORRELATION.md). Ele acrescenta origem
de declaracao, chaves de simbolos, relacoes inversas/FKs e navegacao versionada
entre a mesma ficha e o indice de fontes existente.

- Um unico modelo documental na DSL para operacoes, parametros, entidades e campos: descricao, objetivo, motivacao/contexto, funcionamento/regras, historico/decisoes, termos e referencias. Metadados ausentes sao omitidos.
- Uma unica forma de preencher: metodo estatico nomeado. O caminho normal do Studio nao executa os metodos documentais. O exportador offline do build habilita sua avaliacao, sem SQL, rede ou IA.
- O contrato nativo da Engine continua sendo a ficha entregue pelo MCP. A exportacao acrescenta os metadados documentais e detalha campos/opcoes respeitando a serializacao real.
- O mesmo catalogo publicado e carregado na memoria inclui os textos e termos de busca. Nao ha novo MCP, banco, worker, executor, consulta de documentacao ou filtro de autorizacao.
- A pesquisa existente passa a considerar os termos documentados. Paginacao e consulta por identificador exato continuam no contrato atual.
- Primeiro uso: recorrencia da Clinica, incluindo preparar/revisar/confirmar, paciente/servico/modelo, datas/fuso, intervalo, alteracao de uma ocorrencia ou serie futura, conflitos, validade e recibo de confirmacao.
- Trechos do fonte na ficha ficam para uma evolucao posterior. A pesquisa de fontes existente permanece disponivel.

## Validacao

Conferir a ausencia de avaliacao documental no runner normal; validar metodos declarativos antes de executa-los; repetir exportacoes e comparar o conteudo; conferir nomes/tipos/formatos/opcoes no contrato real; pesquisar recorrencia por termos do usuario; preservar o contrato e a autorizacao de execucao existentes. Nao confundir essas verificacoes com uma homologacao de agendamentos em um banco real.

Desenvolvimento autorizado em 15/12/2026. Esta implementacao nao autoriza deploy.

## Declaracao unica

```csharp
commands.AddCommand("PreverRecorrenciaConsultas", new RecorrenciaInput(), new RecorrenciaOutput())
    .Documentacao(DocumentarMetodoPreverRecorrenciaConsultas);
commands.ParametroEntrada(nameof(RecorrenciaInput.IntervaloDias)).Documentacao(DocumentarParametroIntervaloDias);
commands.ParametroSaida("Ocorrencias.SessaoId").Documentacao(DocumentarParametroOcorrenciasSessaoIdDeRecorrenciaOutput);

private static void DocumentarParametroIntervaloDias(Documentacao d) => d
    .Descricao("Intervalo em dias entre consultas.")
    .Opcao(7, "Semanal")
    .Opcao(14, "Quinzenal")
    .TermosRelacionados("periodicidade", "toda semana");
```

O mesmo metodo `Documentacao` liga um metodo estatico nomeado ao comando,
entidade ou coluna correspondente. Para entidade, declare depois de `AddEntity`;
para uma coluna, selecione explicitamente `entidade.Campo("Nome")`. Isso evita
confundir o retorno fluente de `AddColumn` (que e a entidade) com a coluna.
Os nomes dos preenchimentos seguem o identificador exato declarado na DSL:

| Elemento | Padrao | Exemplo |
| --- | --- | --- |
| Entidade | `DocumentarEntidade<Nome>` | `DocumentarEntidadeSesoes` |
| Campo da entidade | `DocumentarCampo<Nome>DaEntidade<Nome>` | `DocumentarCampoRecorrenciaIdDaEntidadeSesoes` |
| Metodo/operacao | `DocumentarMetodo<Nome>` | `DocumentarMetodoPreverRecorrenciaConsultas` |
| Parametro | `DocumentarParametro<Caminho>` | `DocumentarParametroIntervaloDias`, `DocumentarParametroOcorrenciasOrdem` |

Nos parametros, o caminho conserva os nomes de cada parte, sem os pontos no
identificador C#. Acrescentar o nome exato da operacao ou do contrato quando
necessario para distinguir documentacoes diferentes do mesmo parametro.
Sinonimos e variacoes de negocio ficam nos textos e em `TermosRelacionados`,
sem substituir nomes como `Sesoes` por `Consulta` ou `RecorrenciaId` por
`VinculoSerie` nos nomes dos preenchimentos. O vinculo continua explicito na
chamada `Documentacao`; a Engine nao deduz associacoes pelo nome do auxiliar.
Parametros sao selecionados no comando atual. Caminhos como `Ocorrencias.Ordem`
percorrem colecoes e usam nomes CLR; o exportador resolve os nomes JSON reais,
incluindo `JsonPropertyName`. Parametros inexistentes impedem o export.

Os sete metadados comuns sao `Descricao`, `Objetivo`, `MotivacaoEContexto`,
`FuncionamentoERegras`, `HistoricoEDecisoes`, `TermosRelacionados` e referencias
(`RelacionarOperacao`, `RelacionarEntidade`, `RelacionarCampo`). `Formato`,
`Exemplo` (valor JSON) e `Opcao` acrescentam detalhes de preenchimento ao mesmo
modelo. Exemplos e IDs de opcoes sao conferidos contra o tipo JSON real.
As opcoes ja declaradas em `Enumerable` levam seus IDs e rotulos; enums .NET
preservam o valor serializado e usam `DescriptionAttribute`, quando presente,
ou o nome do membro como rotulo. Nao renumerar opcoes.

## Exportacao e consulta

`--export-business-catalog` habilita um escopo documental somente durante a
consolidacao/exportacao existente. Sem esse escopo, os preenchimentos nao sao
executados e os seletores de parametros reutilizam um objeto inativo, sem alocar
um objeto por campo. A descricao legada continua sendo fallback.

Antes de executar um preenchimento, a Engine confere que ele e um metodo estatico
nomeado e que suas instrucoes usam somente constantes, arrays de strings e os
preenchimentos de `Documentacao`. Lambdas, capturas, leitura de estado, loops,
rede, relogio e chamadas auxiliares arbitrarias sao rejeitados no build. Nao e
uma nova politica de autorizacao; e o contrato declarativo da exportacao.

O manifesto documental e compilado com a metadata nativa. O exporter da API
inclui `x-yeshua-documentation` na operacao e nos campos, alem de descricoes,
formatos, exemplos e `x-yeshua-options`. Referencias a comandos/entidades/campos
sao validadas. A consolidacao conserva os vinculos ao copiar metadados de
entidades e campos, inclusive os campos standard.

O adaptador existente entrega `documentation` junto da operacao e conserva os
metadados dentro de `inputSchema`/`outputSchema`. Nao ha versoes curta/estendida
nem nova chamada documental. O catalogo prepara o texto pesquisavel uma vez ao
carregar; `query` normaliza acentos, caixa e palavras de ligacao, e procura os
termos relevantes nos nomes e metadados. `operation` permanece a consulta exata.
Nenhum acesso a SQL, fonte, Swagger ou servico semantico ocorre nessa pesquisa.

### Derivação de termos

`DerivacaoDeTermos` associa um termo principal e suas variantes ao elemento
documentado na DSL. O catálogo exporta esse grupo como `termDerivations` na
ficha, junto dos vínculos existentes. `TermosRelacionados` continua registrando
conceitos associados, como `agenda` para a entidade `Sesoes`.

```csharp
// DocumentarEntidadeSesoes
.DerivacaoDeTermos("sessão", "consulta", "agendamento")

// DocumentarMetodoAgendarAtendimento
.DerivacaoDeTermos("agendar consulta", "criar sessão", "criar consulta", "novo agendamento")
```

Quando a consulta normalizada coincide com uma expressão declarada diretamente
na operação, ela vem antes das correspondências da busca textual. O vocabulário
da entidade fica na sua ficha. Cada ação declara suas próprias expressões, como
`começar a consulta` para `IniciarAtendimento`. A consulta por ID e a paginação
usam a mesma ferramenta `yeshua_business_operations`.

## Piloto da Clinica

- `M000002`: significado de Paciente, Servico e Sesoes; opcoes existentes sao
  exportadas automaticamente com IDs/rotulos.
- `M000005`: agenda como ponto inicial, pacientes, configuracao do profissional
  e distincao entre consulta individual e recorrencia.
- `M000006`: servicos, IDs dos modelos e versao do mesmo item selecionado.
- `M000009`: previsao/confirmacao e todos os parametros de entrada, escolhas por
  ocorrencia e indicadores principais do resultado. Horarios usam exatamente
  `yyyy-MM-ddTHH:mm`, sem segundos ou offset, no fuso America/Sao_Paulo.

O catalogo armazenado da Clinica foi regenerado a partir da API real em modo
offline. Inclui tambem as operacoes ja presentes no codigo que estavam ausentes
do artefato antigo, sem mudar grants ou autorizacoes de endpoints. O build
oficial continua regenerando o pacote pelo mesmo caminho nativo.
