# PR #81 — reconciliacao de conteudo com main — 2026-12-01

Esta entrega prepara o conteudo no workspace. **Nao confirma sincronizacao da
ancestralidade Git, commit, push ou PR mergeable.** A ordem proibe Git de escrita
pelo terminal; nenhuma ferramenta de atualizacao da branch pelo aplicativo esta
disponivel nesta sessao. Publicacao posterior pelo aplicativo ainda nao verificada.
Nao foi tentada alternativa para contornar a protecao de `.git`.

## Referencias verificadas no GitHub

- PR: https://github.com/playsistemasinteligentes/YeshuaCreator/pull/81
- Branch: `codex/task-dfdacb60af90415080847626715fd16e`.
- HEAD publicado/local: `552df521c87d9313c8b58b828822300d863a5073`.
- Main consultada: `1c91fabe40ea6e4be7e8fe885462ce0cf0d1e2e9`.
- Base comum: `5e842674a3208e404fc87ea4bbcef506dd6466c8`.
- Estado antes da publicacao: diverged, 1 ahead, 4 behind,
  `mergeable=false`, `mergeable_state=dirty`.
- Main inclui os dois commits de trabalho do PR #80, seu merge
  `4abff855fd4e4b4ad708071905d791c5f07cbdb9` e a versao global 1.0.26.
- Evidencias: `remote-state-before-publication.json` e reconsulta em `remote-state-final.json`.

## Conteudo preparado

A API GitHub somente leitura identificou 28 arquivos alterados entre a base comum
e a main fixada acima. Apenas AGENTS.md se sobrepoe ao trabalho original do PR #81.
Os 27 arquivos sem sobreposicao foram copiados integralmente do SHA fixo da main;
cada blob foi validado pelo SHA-1 Git informado na API, antes e depois da copia.
Nenhum arquivo veio da tarefa OAuth separada d80a8b0c-cc86-4b9d-a5fb-9fd6ff567cb7.

AGENTS.md preserva integralmente as instrucoes da main; o bloco original #79 foi
preservado uma unica vez em registro historico no final, separado da insercao
concorrente no inicio do arquivo. Uma nota atual distingue conteudo reconciliado
de ancestralidade/publicacao ainda pendentes. Sem marcadores de conflito.
Todos os demais arquivos originais do PR #81 continuam identicos ao seu HEAD,
incluindo as movimentacoes para o Shared da Central e a remocao das copias antigas.
Directory.Build.props apenas reproduz a versao 1.0.26 da main; nao houve incremento.

`git diff --check` passou. Nenhum merge, commit, push, fetch ou escrita no indice,
refs ou objetos de `.git` foi executado. A main remota nao foi alterada.
Importar arquivos **nao torna a main ancestral da branch**.

## Testes executados

Os testes .NET usam `--artifacts-path /tmp/issue81-sync-dotnet`, sem alterar HOME,
permissoes ou sandbox. A primeira tentativa OAuth, nos artefatos padrao existentes,
parou com CS2012: DLL em obj/Debug/net8.0 estava em filesystem somente leitura.
A repeticao usa o codigo reconciliado e uma pasta de build nova em /tmp.

- OAuth: **115 passaram, 2 skips, zero falhas**. `dotnet test tests/Central/Yeshua.Central.BusinessMcp.Tests --artifacts-path /tmp/issue81-sync-dotnet --nologo -v minimal`.
- Operacional: primeira execucao com artifacts em /tmp teve 122 passaram, 3 skips e 1 falha ambiental. O teste VersionedDeployDashboardIsDiscoveredWithoutPerPanelAdapter procura AGENTS.md nos ancestrais de AppContext.BaseDirectory; /tmp nao fica dentro do repositorio. Repeticao usa `dotnet test tests/OperationalIntelligence/Yeshua.OperationalIntelligence.Api.Tests --artifacts-path /workspace/tasks/dfdacb60af90415080847626715fd16e/artifacts/issue81-sync-dotnet --nologo -v minimal`, com pasta nova dentro do workspace: **123 passaram, 3 skips, zero falhas**. Nao houve alteracao do teste.
- Node validador + deploy: `node --test scripts/operational/validate-mcp.test.mjs tests/ReleaseAutomation/deploy.test.cjs`: 8 passaram.
- OAuth/deploy: `python3 tests/ReleaseAutomation/agent-oauth-deploy.test.py`: 5 passaram.
- Ponte administrativa: `python3 tests/ReleaseAutomation/deploy-bridge.test.py`: 16 passaram.
- Infraestrutura: `node --test infrastructure.test.mjs` no diretorio agent: 7 passaram.
- Observabilidade deploy: `python3 tests/ReleaseAutomation/deploy-observability.test.py`: 10 passaram.
- Release + workflow: `node --test tests/ReleaseAutomation/release.test.cjs tests/ReleaseAutomation/workflow.test.cjs`: 7 passaram, **4 falharam**.
- Deploy Presenca: `python3 tests/ReleaseAutomation/presenca-deploy.test.py`: 2 passaram, **1 erro ambiental**.

A falha de deploy vista na entrega original da #79 agora passa com a correcao
exata incorporada da main. As quatro falhas de release sao preexistentes: a fixture
le a versao corrente, mas quatro assercoes assumem inicio em 1.0.0. Na main atual
o incremento sintetico e 1.0.27. Reproduzidas as mesmas quatro falhas com props da
main fixada e script/teste inalterados em diretorio separado /tmp, sem repositorio
Git: 6 passaram, 4 falharam. Nao foi normalizada a fixture nem alterada a versao.

O erro Presenca e na criacao de TemporaryDirectory em /home/agent, somente leitura.
Nao foram mudados HOME, ACL, fixture privada ou guards para passar esse teste.
Portanto a regressao ampliada **nao esta integralmente verde**.

Lista completa dos arquivos alterados/adicionados: `changed-files.txt`.

## Publicacao ainda necessaria

O aplicativo deve publicar a resolucao na mesma branch, sem force push. Para
concluir a sincronizacao de historico, tambem precisa incorporar a main como
ancestral por seu mecanismo autorizado. Um commit comum contendo os arquivos da
main nao satisfaz essa condicao. Se houver atualizacao nativa da branch pelo
GitHub/aplicativo, executa-la na branch do PR, nunca integrar o PR na main.

Depois dessa etapa, verificar novamente SHA remoto, `behind_by=0` em relacao a
main vigente, `mergeable=true` e os checks. Nao anunciar novo SHA ou mergeabilidade
antes dessa resposta. Nenhum acesso de producao, OAuth real, negocio, deploy ou
alteracao da tarefa separada foi realizado.
