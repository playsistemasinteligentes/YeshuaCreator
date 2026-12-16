# Manutenção do MCP Read

## Estratégia e fonte oficial

O MCP Read usa como ponto de entrada o Explorer existente, em
`src/OperationalIntelligence/Yeshua.OperationalIntelligence.Api/Documentation/Explorer.md`.
O mesmo texto é embutido no binário e entregue por `yeshua_explorer` e GET
`/explorer`. As instruções do servidor já encaminham o agente para essa ferramenta.
Este documento registra a estratégia de manutenção; não é outro guia carregado
no atendimento nem outra fonte de instruções em runtime.

A orientação geral ensina o percurso. As particularidades de cada aplicativo
continuam na documentação da DSL e nas fichas geradas pela Engine. A API de destino
continua decidindo os acessos e retornando o estado atual dos dados. O índice
permite aprofundar a implementação, sempre no commit correspondente à ficha.

## Percurso da primeira conversa

1. Ler o Explorer e reconhecer o objetivo do usuário.
2. Descobrir aplicativo, pesquisar a intenção e abrir o contrato exato.
3. Ler regras, relações e entrada/saída; consultar IDs e pedir somente o que falta.
4. Concluir o OAuth oficial quando necessário e executar dentro da ordem recebida.
5. Distinguir aceite, conclusão, conflito, validação e resultado incerto.
6. Aprofundar em fontes quando a tarefa exigir implementação, seguindo identidades.
7. Resolver o caso ou preparar o chamado na Central com relato revisável e protocolo.

O guia diferencia conta/tenant, OAuth do usuário e autenticação do agente Codex.
Também distingue direitos do aplicativo e administração do datacenter. O suporte
normal não depende de ferramentas administrativas como alternativa a uma negativa.

## Organização do conhecimento

- Explorer: uso do MCP, tomada de decisão, contratos, identidade, erros e suporte.
- DSL/fichas: objetivo, motivação, regras, opções, parâmetros e relações do app.
- Índice: símbolos, declarações, referências e chamadas de uma versão identificada.
- APIs: dados e estado atual da operação autorizada.
- Logs/traces/métricas: evidências administrativas, conforme acesso e finalidade.

Não duplicar regras particulares no guia geral. Novos aplicativos entram pela
descoberta e suas fichas. Não criar outro MCP, agente obrigatório, worker,
sinopse por aplicativo ou busca documental paralela. O material para navegação
humana permanece na etapa futura de Presença, issue #122.

## Critérios de revisão e atualização

Antes de editar o guia, identifique a lacuna e confira o contrato ou a resposta
real. Mantenha aqui a estratégia e no Explorer o único texto de instruções.
Regras de um aplicativo pertencem às fichas da DSL. O guia muda com o código
que o publica, por commit, junto com a capacidade descrita.

Revise primeira entrada, consulta e gravação conforme o schema, diferença
entre login e acesso negado, revisão de recorrência, acompanhamento de processo
assíncrono, resolução e retorno de um símbolo de fonte, e relato de suporte.
Use contas e dados autorizados quando houver execução real. A validação de
descoberta e navegação é somente leitura.

Os testes locais conferem os contratos, o mesmo guia por HTTP/MCP e a navegação
documento/fonte. O ensaio do resolvedor com o índice real deve usar conexão de
leitura, preservar o commit, não iniciar migrations e não executar negócios.
Para testar a autonomia, use o avaliador existente em sessões isoladas. A suíte
`mcp-read` pergunta sobre a Clínica, o Memórias, um relato de suporte do Fiscal
e a navegação da ficha até o fonte e de volta. O agente recebe apenas as
ferramentas públicas de leitura e o ponto de entrada. O avaliador confere os
contratos efetivamente abertos e o retorno à ficha no mesmo commit. Revise
também a resposta escrita para detectar omissões ou conclusões sem evidência.

```powershell
node scripts/operational/evaluate-mcp-agent.mjs --suite mcp-read --output .artifacts/mcp-read-evaluation
```

O avaliador lê o guia servido pela conexão configurada em `--url`. Por padrão
é o MCP público. Se o modelo padrão não estiver disponível, informe um modelo
oferecido pela conta com `--model`. Registre qual versão foi avaliada e mantenha os resultados e
as lacunas separados por cenário. Os resultados não substituem testes de
consentimento, execução real ou do plugin instalado no cliente final. A
[validação da issue 129](evidencias/issue-129/VALIDATION.md) separa a revisão
local das observações feitas no catálogo público.

Atualizar o guia junto da capacidade entregue. Conferir os schemas anunciados,
as respostas reais e os exemplos. Atualização de conexão pode ser necessária em
clientes que guardaram schemas anteriores. Publicação continua exigindo ordem
explícita do operador.

## Ensaio de leitura contra um índice existente

`ReadOnlyPublishedSourceTests` é um teste opt-in no projeto de testes da API
operacional. Não é outro serviço ou publicador. Ele lê o catálogo instalado como
recurso da assembly, usa o resolvedor candidato e consulta um snapshot já existente.
Não inicia hosts, migrations ou importações; não executa operações dos aplicativos.
As tabelas temporárias pertencem somente à sessão das consultas existentes.

O cenário de referência é `Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas`.
Devem ser informados explicitamente estes parâmetros de ambiente:

- `YESHUA_SOURCE_PROBE_CATALOG_ASSEMBLY`: assembly do catálogo publicado.
- `YESHUA_SOURCE_PROBE_COMMIT`: SHA completo esperado do catálogo e dos fontes.
- `YESHUA_SOURCE_PROBE_APPLICATION`: aplicativo do snapshot.
- `YESHUA_SOURCE_PROBE_OPERATION`: operação exata a verificar.
- `YESHUA_SOURCE_PROBE_BUILD_ID`: identificador exato do snapshot existente.

O processo recebe a conexão de consulta já configurada em
`Mcp__DatabaseQuery__Connections__OperationalIntelligence`; um runner isolado pode
fornecê-la privadamente por `YESHUA_SOURCE_PROBE_CONNECTION`. Não há fallback para
uma conexão administrativa de migration e nenhuma conexão é impressa. O banco
esperado é `YESHUA_OPERATIONAL_INTELLIGENCE`. Sem os parâmetros de cenário, o
teste fica inconclusivo; não descobre um destino para executar implicitamente.

Executar somente `FullyQualifiedName~ReadOnlyPublishedSourceTests`. O teste
`SourceRepositorySqlTests` é outro cenário: cria um banco descartável e nunca
deve receber a conexão do índice publicado. O ensaio de leitura confere chave
exata, query de cliente antigo, nome Tipo.Metodo, implementação parcial, hint de
arquivo, retorno à ficha e rejeição de commit diferente. Seu resultado valida
o consumidor candidato contra os dados consultados; não publica essa correção.
