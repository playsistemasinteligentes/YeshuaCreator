# Sessão diagnóstica vinculada ao chamado

A Ajuda da Central fornece a mesma coleta para os aplicativos do Front compartilhado.
O chamado continua sendo o agregado principal. M000006 acrescenta duas entidades
internas, acessíveis pelos Commands de suporte: sessão limitada e manifesto. O
estado do chamado não é alterado ao iniciar ou encerrar a demonstração.

## Fluxo e prontidão

Na Ajuda, `Reproduzir problema` prepara a mesma sessão e acompanha a prontidão
automaticamente, com dois segundos entre consultas sequenciais somente durante
essa preparação explícita. O prazo é de noventa segundos, comportando os dois
ciclos normais de confirmação do Worker. Não há botão de verificação manual nem
alteração do polling dos Workers. Falha ou prazo excedido libera o formulário para
enviar o chamado sem reprodução; nunca apresenta prontidão presumida.

Após o sinal verde, o usuário escolhe `Gravar minha narração também` e confirma
`Começar`. A confirmação revalida a prontidão, inclusive após a permissão do
microfone. O mesmo SessionRecorder, upload e saga de transcrição do relato comum
são reutilizados. Falha de prontidão após iniciar a voz finaliza e preserva o
relato, sem iniciar a reprodução técnica indevidamente.

A janela modal fecha ao começar e a navegação na mesma aba permanece disponível.
O indicador fica no cabeçalho junto da Ajuda e distingue reprodução sem narração,
com narração ativa ou com narração pausada, mostrando a duração real do gravador.
Em telas pequenas ocupa uma linha adicional do próprio cabeçalho, com ajuste do
espaçador para não cobrir a página. Estado de microfone não é persistido nem
anunciado como retomado após recarga; os limites existentes do navegador continuam.

`Finalizar reprodução` no cabeçalho interrompe a admissão de ações e finaliza a
voz em uma única ação, abrindo imediatamente o mesmo rascunho para revisão. O
indicador do cabeçalho e a seção de preparação desaparecem, sem apresentar a
consolidação do servidor como uma pendência do usuário. Não há novo controle de
pausa. Falha de um encerramento não impede a tentativa do outro e preserva o relato.
Somente o envio do áudio e sua transcrição precisam terminar para a revisão e o
envio normal; a saga existente consolida as evidências independentemente da tela.
Não há polling automático das evidências no formulário. O botão de envio permanece
visível no rodapé da área rolável. Finalizar não envia: somente `Enviar chamado`
confirma a abertura. Depois do protocolo, `Novo chamado` limpa o formulário e cria
outro identificador sem aguardar as evidências do anterior.

A aba `Meus chamados` consulta `ListarMeusChamadosSuporte`, declarado na DSL da
Central em M000008 (somente contrato, sem novas tabelas). A consulta é paginada no
servidor, dez itens por página na interface e limite de cinquenta por requisição.
Conta e lista somente chamados abertos, filtrados por tenant e usuário do contexto;
não aceita identidade fornecida pelo navegador. A ordenação usa data de abertura e
identificador. A lista projeta apenas protocolo, assunto, aplicativo, tela, data e
estado da última coleta; não carrega descrições, áudios ou manifestos. A abertura
de um item reutiliza as consultas privadas existentes para relato e evidências.
O acompanhamento fica nessa aba, por consulta explícita, sem worker adicional,
alteração de retenção ou retomada automática de reprodução.

Preparar cria um DiagnosticSessionId e uma PolicyRevision, vinculados ao chamado,
ao aplicativo, tenant e usuário autenticados. A política autoriza apenas metadados
seguros por dez minutos. O Front comprova sessionStorage e exclusao local por sessao com Web Locks; o Command exige nova
verificação da API, Worker necessário, Collector, Loki e Tempo antes de Recording.
A confirmação de prontidão vale dez segundos. Uma falha deixa a sessão Preparing.
As consultas/comandos diagnosticos do Front tem limite total de dez segundos,
incluindo a espera da credencial e leitura da resposta. Uma verificacao falha
retira a indicacao Ready; nao cancela o single-flight de credencial compartilhado
nem muda a chamada de negocio. A previa da imagem precisa carregar antes do
consentimento.

A API consulta a autoridade Central com a autenticação HMAC de módulos existente.
API e Worker só confirmam prontidão com o exportador OTLP existente habilitado;
ConsoleJsonl isolado não comprova entrega a Loki/Tempo e não habilita Ready.
A autenticação convencional e a policy padrão do aplicativo continuam necessárias
para pedidos do navegador; o header diagnóstico não concede acesso. A URL da
Central vem da configuração de implantação e a base do aplicativo vem do catálogo
revisado, preservando `/apps/<alias>/`. Não há URL fornecida pelo navegador.

O Worker recebe as sessões pelo sincronizador existente e valida cada revisão na
mesma autoridade. No próximo GET já programado, confirma sessão/revisão e horário
em corpo assinado. A API só considera essa confirmação por noventa segundos.
Isso pode exigir dois ciclos normais antes de Ready. Instâncias que recebem um
registro marcado atualizam sob demanda antes da borda do registro. Nenhuma porta
ou endpoint de Worker foi criado. O padrão de polling continua 30 s, mínimo 5 s;
configurações anteriores, inclusive Presença em 5 s, são preservadas.

O atualizador tem single-flight por sessão/revisão/ator/instância, cache de até
256 entradas, timeout de dois segundos e cache negativo de dois segundos. A
política instalada é reutilizada; sua concessão de uso tem validade máxima de cinco
segundos, renovada somente por execução diagnóstica explícita ou pela reconciliação
existente. Essa renovação curta é necessária para verificar encerramento/drenagem
sem timer ou rede nas operações normais. Não significa uma única consulta durante
todos os dez minutos: há uma consulta inicial compartilhada e renovações limitadas.
Uma partição interrompe D2 quando a concessão vence; o negócio continua.

## Captura, isolamento e limites

Sem sessão, Front retorna a mesma Promise de fetch, Shared retorna antes do cache,
e a política usa o índice de alvos comuns, sem percorrer sessões da Ajuda. Não há
nova Activity, consulta, serialização ou captura diagnóstica no caminho normal.
Alvos D2 administrativos anteriores conservam seus seletores e comportamento.
A projeção anônima da política omite os alvos e a auditoria das sessões da Ajuda;
o snapshot completo exige a assinatura do Worker.

sessionStorage mantém uma sessão na aba, com identificação do ator; troca de ator
remove o contexto, o dialogo privado e as URLs temporarias de imagens. Web Locks
impede que uma aba duplicada ou aberta pela aba original reutilize a sessao copiada
pelo navegador. A restauracao so admite captura depois de adquirir a exclusao.
Sem essa capacidade em contexto seguro, o Front nao declara prontidao nem cria
a sessao; o chamado por texto continua disponivel. Nao ha rede para essa exclusao. O indicador continua durante SPA/reload e informa perda de
confirmação ou expiração. O contrato compartilhado registra navegação, CRUD, abas,
ações declaradas, chamadas autorizadas, códigos de erros e visibilidade de um
resultado. A ação pode fornecer um causationEventId à chamada e ao resultado
visual. Cada HTTP tem uma admissao HttpStarted e uma conclusao com RequestEventId;
ausencia de conclusao e lacuna, mesmo se outros traces existirem. O encerramento
leva um recibo limitado dos IDs ainda na fila e do sinal de perda local; se os
eventos declarados nao chegarem, o manifesto nao pode ser Complete. Páginas customizadas usam `window.yeshuaFront.diagnostics.recordAction`
e `recordVisual` com metadata explícita; não há varredura de cliques ou valores.

A sessão aceita até 100 eventos de Front, lotes de 25, fila de 100 e corpos de
64 KiB. Até oito processos recebem um orçamento independente de 50 decisões D2,
no máximo 500 eventos/decisões ao todo. O contador de backend mede decisões de
captura, não linhas exportadas nem spans (uma decisão pode produzir mais de uma
transição). Repetir instalação ou reconciliar snapshot não reinicia a cota; reinício
de processo consome outro dos oito orçamentos. O manifesto mostra o orçamento
alocado e os eventos recebidos, sem afirmar contagem exata global do backend.

DiagnosticSessionId, revisão e início da cadeia são persistidos em ySaga,
ySagaStep, yInbox e yOutbox pela migration standard S000010. A Engine gera
hidratação, contexto, envelopes e bordas dos seis Studios ativos. QueueMessage e
identidade operacional carregam o mesmo contexto. Cada registro valida tenant e
usuário antes de usar D2; IDs propagados não são autorização. Se a política estiver indisponível, o registro
confiável preserva a correlação para continuação, mas não autoriza captura D2. Uma reprodução nova
validada prevalece sobre o contexto diagnóstico antigo, mantendo a causalidade.

## Encerramento, evidências e privacidade

Encerrar interrompe a admissão de ações no Front antes da chamada HTTP. A Central
registra Stopped e Draining por até trinta segundos, limitado pela expiração.
Somente cadeias admitidas antes desse marco continuam; uma concessão já emitida
pode persistir por no máximo cinco segundos. O polling conserva seu papel de
reconciliação. Uma saga padrão agenda a consolidação na expiração e antecipa sua
execução para quinze segundos apos a drenagem quando há encerramento explícito.
Essa margem permite os dez segundos do tail sampling e os dois segundos de batch
do Collector existente. Nao estende D2 nem altera polling. A consulta apos a
drenagem mostra Consolidating enquanto a saga aguarda a ingestao.

A consolidação usa a saga e a Outbox/Inbox existentes da Central. O step
`ConsolidarEvidenciaChamado` é uma espera declarada na DSL M000006:

1. O worker da saga prepara a sessão e persiste `support.diagnostic.collect`
   na mesma transação do step. Não abre outra transação nem consulta Loki/Tempo.
2. A Outbox entrega pelo provedor local `SupportDiagnostics`, fixado no pedido
   inclusive em recuperação/retry. O pedido contém somente identidades e janela;
   a leitura da sessão termina antes da consulta externa, sem transação SQL aberta.
3. O recibo `central.diagnostic.collected` entra pela Inbox existente, atomizado
   com a confirmação da entrega. O worker padrão libera o step para aplicar
   manifesto, estado `EvidenceReady` e conclusão da saga na mesma transação.

A fábrica existente resolve a estratégia diagnóstica através do contrato
`ISupportDiagnosticCollector`; a implementação permanece no workflow da aplicação.
O vínculo sessão/chamado/revisão/tenant/ator/janela é conferido antes da consulta e
novamente na aplicação. A Inbox conserva a deduplicação por pedido/step; uma falha
de persistência desfaz pedido ou manifesto junto do respectivo estado da saga.
Cancelamento do worker não vira recibo de sucesso. A indisponibilidade de telemetria
continua produzindo lacunas explícitas e manifesto parcial/inconclusivo, conforme
as regras existentes; falha terminal da entrega chega ao step como falha.

Os nomes das duas filas existentes são preservados: `audio.transcribe.outbox` e
`central.audio.transcribed.inbox`. A DSL acrescenta os contratos de diagnóstico às
mesmas filas, sem outro consumidor, polling, processo ou container. Essa entrega
local não publica o diagnóstico no executor de áudio; os nomes antigos permanecem
por compatibilidade. Não há mudança na Engine, no UnitOfWork ou nas tabelas.

Em `Meus chamados`, a falha terminal da saga da última coleta produz
`Não concluídas`, mesmo quando o JSON antigo permanece `Preparing/Consolidating`.
O chamado já aberto e seu protocolo continuam válidos. A correção não reprocessa
automaticamente as coletas antigas que esgotaram tentativas.

O parser existente consulta Loki por
aplicativo, sessao, tenant, ator e periodo, no maximo 1.000 linhas. Tempo pesquisa
ate vinte traces e consulta seus spans por ID, inclusive IDs observados no Front
e em Loki que ainda nao apareceram no indice de busca. Cada resposta tem teto de
2 MB e deadline de cinco segundos cobrindo headers e corpo; a consolidacao de
consultas tem deadline total de quinze segundos. A assinatura de prontidao usa o
mesmo limite de corpo/prazo. Nao ha espera ilimitada apos ResponseHeadersRead.

O filtro da consulta nao e autorizacao nem prova de correlacao. Cada envelope e
span e verificado novamente: aplicativo, sessao, revisao, tenant, ator e tupla
TraceId/RootOperationId/OperationId/ExecutionId. O manifesto v2 lista cobertura por
chamada; IDs de traces encontrados em busca, isoladamente, nao comprovam spans.
Admissoes HTTP sem conclusao, tuplas sem contraparte, limites, falhas, ausencia de
prontidao e continuidades assincronas admitidas sem encerramento observado geram
lacunas. A correlacao de transicoes Saga/Inbox/Outbox inclui o TraceId ativo apenas
quando a politica ja autoriza a sessao diagnostica; o payload de baseline e
preservado. A conclusao tecnica da captura nao implica sucesso do negocio.

Complete exige cobertura de todas as chamadas admitidas observadas e das tuplas
retidas conhecidas, sem lacunas. Nao prova eventos que nunca chegaram, resultados
do negocio, nem toda a infraestrutura. Partial/Inconclusive explicam perdas ou
incerteza. Manifestos v1 antes marcados Complete sao reclassificados Partial ao
ser consultados, pois nao fizeram verificacao causal por chamada. O manifesto nao
copia linhas de log, spans integrais, payloads nem conteudo privado.

A fase enriquecida reutiliza o Front e os Commands normais. RegistrarEvidencias-
DiagnosticoChamado recebe um snapshot estrutural: aplicativo, tela, tipo de vista,
visibilidade e, quando declarados seguros, nome/classificacao/visibilidade/estado
dos controles. Ate cinco snapshots, com ate trinta campos cada, sem valores,
HTML, texto de registros ou pixels originais. Campos de classificacao ausente,
NeverCapture ou UserApproved sao excluidos da captura automatica. Os controles
sao pontos explicitos da arquitetura; nao existe varredura indiscriminada do DOM.
Paginas customizadas podem usar recordVisual com view explicita; sem metadata de
campos segura, somente a estrutura e visibilidade da vista entram no snapshot.

O usuario pode revisar uma imagem SVG derivada desse snapshot e autorizar sua
inclusao, ate tres imagens por sessao. Previa e servidor usam o mesmo contrato de
bytes versionado, comprovado por SHA-256 canonico em .NET e Chromium. O servidor
gera somente elementos SVG fixos e texto escapado; nunca aceita SVG arbitrario,
URL de imagem ou pixels de tela enviados pelo navegador. Persiste metadata de
aprovacao, hash e tamanho; o manifesto guarda a referencia. ConsultarArtefato-
DiagnosticoChamado reconstrui a imagem imutavel e verifica ator, tenant, hash e
prazo de sete dias. Nao existe copia de bytes de imagem em SQL ou arquivo para
sobreviver ao prazo. O snapshot de metadados segue a retencao do manifesto.

ConsultarColetasDiagnosticasChamado lista ate vinte coletas do proprio chamado e
ator. A Ajuda navega do chamado para coleta, linha do tempo, acao/HTTP/resultado,
cobertura Loki/Tempo e referencias restritas. Classificacao deterministica aponta
VisualMismatch somente com a mesma causa semantica e HTTP 2xx, FrontErrorObserved,
HttpFailureObserved, CaptureIncomplete ou Undetermined. Sao observacoes, nao uma
afirmacao de causa raiz, e nao exigem outro provedor de IA.

A narracao/transcricao reutiliza a gravacao, revisao e abertura do chamado. A
referencia privada e atualizada idempotentemente em ConsultarDiagnosticoChamado,
inclusive depois da consolidacao; o envio do chamado nesta aba solicita essa
atualizacao. A navegacao permite abrir o relato revisado pela consulta de negocio
existente, sem copiar texto para o manifesto. Audio conserva a retencao volatil
existente de sete dias; tamanho desconhecido e integridade nao inspecionada sao
explicitados. A descricao revisada segue a retencao do chamado. Nenhuma copia
adicional de transcricao/audio e criada, e nenhum hash de audio e inventado.

NeverCapture prevalece sobre a revisao: a imagem derivada so usa a estrutura ja
sanitizada; a confirmacao nao habilita valores proibidos. Query strings, headers,
credenciais, mensagens brutas, conteudo clinico, DOM integral, console e video
continuam excluidos. Nao ha IDs de diagnostico em labels Prometheus.

## Ativação futura

Não houve deploy ou migration nesta tarefa. Usar o deploy oficial existente após
autorização separada. Aplicar S000010 nos aplicativos e M000006/M000007 na Central pelo
Studio/migration existente antes de executar os novos binários. Os Compose usam
a chave privada de módulos já existente e `OperationalControl:DiagnosticAuthorityBaseUrl`.
Sem chave/configuração e exportador OTLP, a captura fica sem prontidão; não há chave padrão ou nova
fonte de segredo. Collector/Loki/Tempo devem ser alcançáveis na rede privada pelos
endereços existentes (substituições de implantação em `SupportDiagnostics`).

Consulta somente de leitura em 04/12/2026 confirmou que o alias Central aponta
para YESHUA_CENTRAL, com VIEW DEFINITION, e nao possui as tabelas diagnosticas nem
as novas colunas standard. Isso e impedimento concreto para a cadeia desta
revisao nesse banco. Nenhuma migration foi aplicada. Acesso a outro escopo de
teste, ator/chamado e cenario de fila nao foi presumido.

Testes e matriz vigentes: [retomada integral](evidencias/issue-89/continuation/VALIDATION.md).
A matriz anterior permanece como historico, com sua declaracao de cobertura corrigida.

## Validação da consolidação por Outbox em 11/12/2026

Foram aprovados 58 testes de suporte, com três testes de infraestrutura ignorados
por dependerem de destinos explícitos. A suíte nova percorre os handlers reais
dos workers de Saga, Outbox, Inbox e aplicação, usando persistência simulada
transacional que rejeita transações aninhadas. Cobre rollback do produtor e do
manifesto, falha terminal/transitória, retorno repetido, cancelamento, isolamento
de sessão/revisão/tenant/ator/janela e sessão já consolidada. A composição real
resolve a estratégia e conserva os quatro workers e as duas filas existentes.
A API Central compila; a borda de espera e os contratos foram regenerados pelo
Studio em `--codegen-only`, sem SQL.

A consulta de situação foi executada somente por leitura no banco Central:
sete chamados do operador retornaram, quatro com saga falha; esses quatro deixam
de ser apresentados como preparação pendente pela projeção corrigida.
Isso valida a consulta real, não uma execução completa da coleta em produção.
Nesta entrega não houve deploy, escrita no banco, migration, publicação no broker
ou retomada de coletas falhas. O ciclo real com SQL/Loki/Tempo ficará para a
publicação autorizada; os testes simulados não a substituem.

## Contratos de consulta de referencia

O cliente segue as APIs oficiais de [Loki](https://grafana.com/docs/loki/latest/reference/loki-http-api/)
e [Tempo](https://grafana.com/docs/tempo/latest/api_docs/).
O deadline do corpo e explicito porque [ResponseHeadersRead](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcompletionoption?view=net-8.0)
encerra o alcance de HttpClient.Timeout na recepcao dos headers.

O isolamento cobre a copia inicial de [sessionStorage pelo opener](https://developer.mozilla.org/en-US/docs/Web/API/Window/sessionStorage),
usando a exclusao de mesma origem de [Web Locks](https://developer.mozilla.org/en-US/docs/Web/API/Web_Locks_API).
