# Orientação inicial do agente de suporte

## Estratégia e fonte oficial

O ponto de entrada é o Explorer existente, em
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

## Critérios de revisão

Revisar cenários de primeiro uso: descobrir um aplicativo desconhecido; executar
consulta e alteração conforme schema; distinguir erro 400, acesso negado e login;
conduzir uma operação em etapas como recorrência; resolver símbolo XML longo;
chegar à implementação parcial; abrir chamado com o contexto da conversa.

Os testes locais conferem os contratos, o mesmo guia por HTTP/MCP e a navegação
documento/fonte. O ensaio do resolvedor com o índice real deve usar conexão de
leitura, preservar o commit, não iniciar migrations e não executar negócios.
Um teste com cliente/agente novo após a publicação complementa esses testes;
eles não constituem homologação de todas as funcionalidades dos aplicativos.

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
