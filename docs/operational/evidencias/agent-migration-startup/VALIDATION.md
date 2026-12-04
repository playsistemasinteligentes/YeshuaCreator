# Recuperacao da migration de AgentTasks — 03/12/2026

O deploy `pr101-shared-20261203` publicou o PR #101 e falhou na subida da
Inteligencia Operacional. O container reiniciava com exit 134; logs SQL 207
indicavam `Invalid column name 'ExecutionLimitSeconds'`. O ledger real tinha
somente migrations 001 a 005, sem nenhuma das cinco novas colunas. Os demais
aplicativos estavam saudaveis. A consulta publica operacional retornava 502.

A migration 006 adicionava a coluna e compilava sua CHECK no mesmo lote.
A CHECK agora usa EXEC para ser compilada depois do ALTER TABLE. Os recursos,
transacoes e identificadores de OI_SchemaMigrations permanecem os mesmos.

O startup da API nao prepara mais o banco. O executavel separado
Yeshua.OperationalIntelligence.Migration e compilado junto e publicado em
/app/migration, sem alterar a publicacao da API em /app. O deploy Shared sobe
dependencias, executa o migrador como agent com entrypoint dotnet, e somente
apos sucesso substitui a API. Nao inicia agentes/tunel no comando de migration.
O caminho oficial continua infra/docker/deploy.sh, alvo shared.

## Validacao executada

- Publicacao .NET do migrador e build dos testes: aprovados, warnings nullable
  preexistentes nos projetos referenciados.
- Dois testes executando o script Shared com comandos Docker de fixture no
  VPS: ordem build -> migration -> API; falha de migration impede substituir API.
- SourceRepositorySqlTests executado no VPS por VSTest: 1 aprovado. Aplica todos
  os seis recursos em banco descartavel e repete InitializeAsync para verificar
  que o ledger impede reaplicacao.
- API compilada inicia em container de teste com rede desligada, conexao SQL
  intencionalmente inacessivel e flags legadas EnsureDatabase/RunMigrations
  habilitadas. GET do Swagger retorna 200: startup nao executa preparacao SQL.
- Executavel real de migration em outro banco descartavel preparado ate 005:
  primeira execucao aplica 006; segunda encerra sem reaplicar. Ledger com seis
  entradas, cinco colunas presentes e mensagem/thread sinteticas preservadas,
  com ExecutionLimitSeconds NULL. A constraint rejeita limite zero (SQL 547).
- Os bancos descartaveis foram removidos pelo proprio ensaio. Nenhuma task de
  producao foi reenviada, cancelada ou retomada durante os testes.

A primeira tentativa de teste SQL deste computador foi impedida pelo acesso de
rede (Acesso negado), antes de conectar. A validacao efetiva foi feita dentro
do VPS. O teste local falho nao foi contado como homologacao.

A publicacao e a saude real apos o deploy devem ser conferidas no recibo
operacional; os testes acima nao afirmam que a nova imagem ja esta em producao.