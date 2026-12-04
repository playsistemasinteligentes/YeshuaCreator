# Evoluir Ajuda para sessão diagnóstica D2 online com prontidão e pacote de evidências

Fonte: https://github.com/playsistemasinteligentes/YeshuaCreator/issues/89

Texto integral consultado em 04/12/2026; atualização remota 2026-12-02T15:45:29Z; comentários: 0.

## Contexto

A Central Universal de Solicitações definida na #17 já permite abrir chamados internos com texto/áudio e contexto básico. O próximo avanço é permitir que o usuário inicie uma coleta diagnóstica vinculada ao chamado, navegue livremente para reproduzir o problema e encerre a coleta para que o Yeshua consolide evidências técnicas e funcionais.

O chamado interno 60591f6a8768489589320c15da5af253 demonstrou a lacuna: o usuário informou que o botão Detalhar da tela de Sessões não abria nada. O contexto atual indicava aplicativo, tela, versão, tenant e usuário, mas não registrava a ação executada, o registro selecionado, a chamada HTTP, o resultado visual nem os identificadores de trace. O diagnóstico foi possível apenas pela leitura do código: a API provavelmente respondia com sucesso e o Front preenchia um formulário oculto.

Esse exemplo também prova que logs de servidor isolados não são suficientes para defeitos exclusivamente visuais.

## Objetivo

Evoluir o botão Ajuda para criar uma **Sessão Diagnóstica do Chamado**, capaz de:

1. ativar captura D2 direcionada e limitada para tenant, usuário e sessão;
2. confirmar explicitamente que a coleta está pronta antes da demonstração;
3. manter a sessão durante a navegação na mesma aba;
4. correlacionar ações de interface, chamadas HTTP, logs e traces;
5. acompanhar cadeias assíncronas em Saga, Inbox, Outbox e Worker;
6. encerrar novas ações, drenar operações já iniciadas e consolidar um pacote de evidências;
7. preservar privacidade, limites de captura e baixo custo no caminho normal.

## Fundação existente que deve ser reutilizada

O Yeshua já possui:

- diagnóstico direcionado D2;
- DiagnosticSessionId;
- seletores por tenant, usuário, componente, operação, entidade, registro e campo;
- início, expiração e limite máximo de capturas;
- campos restritos explicitamente autorizados;
- solicitante, aprovador, justificativa e auditoria;
- marcação de Activity com yeshua.diagnostic_session_id;
- geração da política e instrumentação nas bordas compartilhadas;
- sincronização da política para Workers;
- tela administrativa de sessões D2.

Não criar pipeline paralelo de logs, mecanismo particular por aplicativo nem instrumentação dentro de regras de negócio.

## Decisão arquitetural principal

### Manter a sincronização periódica

O sincronizador atual, com intervalo padrão de aproximadamente 30 segundos e mínimo de 5 segundos, continua sendo o mecanismo de reconciliação, recuperação e convergência eventual.

Esta issue não deve reduzir globalmente o intervalo nem substituir o polling.

### Acrescentar atualização online sob demanda

Ao iniciar uma sessão diagnóstica, a Central grava uma nova revisão da política e devolve:

- DiagnosticSessionId;
- PolicyRevision;
- horário de início;
- expiração;
- limites e campos autorizados.

Quando uma API ou Worker receber uma execução marcada com uma sessão diagnóstica e perceber que sua revisão local está desatualizada, deverá buscar a política imediatamente, aplicá-la em memória e continuar a execução com D2.

A atualização imediata deve:

- ocorrer somente quando houver sessão diagnóstica explícita;
- executar no máximo uma atualização concorrente por revisão/instância;
- usar cache após a primeira atualização;
- não adicionar rede ao caminho comum sem diagnóstico;
- nunca bloquear ou alterar o resultado da operação de negócio;
- falhar de forma segura: se a política não puder ser validada, a operação continua, mas a interface não declara D2 pronto.

O polling de 30 segundos permanece como fallback.

## Fluxo ponta a ponta

### 1. Preparação

1. O usuário abre a Ajuda.
2. A Central cria ou reutiliza o chamado em rascunho.
3. O usuário escolhe **Iniciar coleta diagnóstica**.
4. A Central cria uma sessão vinculada ao chamado, tenant e usuário.
5. A sessão ativa D2 com prazo, limite e campos autorizados.
6. A Central verifica a saúde do pipeline e acompanha a aplicação da revisão.
7. A interface permanece em estado Preparing até possuir evidência suficiente de prontidão.

### 2. Prontidão

A interface deve apresentar cada camada necessária, por exemplo:

- Front: pronto;
- API do aplicativo: pronta;
- Worker relevante: pronto ou atualização sob demanda garantida;
- Collector/Loki/Tempo: disponíveis.

Somente então mostrar:

> Coleta ativa. Pode reproduzir o problema.

Se a prontidão for parcial, mostrar exatamente qual camada não confirmou. Não prometer captura completa.

### 3. Gravação

A sessão permanece na aba atual usando armazenamento por sessão, não armazenamento global do navegador.

O Front compartilhado acrescenta o identificador da sessão às chamadas autorizadas, por exemplo por um header interno validado pelo servidor. O header nunca é autorização suficiente: o servidor deve confirmar que a sessão está ativa e corresponde ao tenant e usuário autenticados.

Enquanto a coleta estiver ativa, registrar de forma limitada:

- aplicativo, módulo, tela, aba e rota lógica;
- ação semântica executada;
- entidade e RecordId quando permitidos;
- mudanças de tela;
- endpoint lógico, método, status e duração;
- erros JavaScript e promises rejeitadas;
- TraceId, RootOperationId, OperationId e ExecutionId;
- logs e traces produzidos pelas bordas existentes;
- narração e transcrição, quando o usuário optar por gravar áudio.

Não capturar todos os cliques, DOM integral, console integral nem vídeo continuamente.

### 4. Propagação assíncrona

DiagnosticSessionId e PolicyRevision devem acompanhar a identidade operacional pelas bordas geradas/compartilhadas.

Avaliar a persistência e propagação necessárias em:

- Command e Receiver;
- chamadas HTTP;
- Saga e SagaStep;
- Inbox e Outbox;
- QueueMessage;
- Worker;
- envelopes causais.

A solução deve sair da Engine/Shared quando for padrão. Código customizado apenas informa contexto seguro específico que não possa ser derivado da arquitetura.

### 5. Encerramento e drenagem

Ao escolher **Encerrar demonstração**:

1. o Front deixa de iniciar novas ações vinculadas à sessão;
2. a sessão entra em Draining;
3. operações assíncronas já iniciadas continuam correlacionadas por uma janela curta e limitada;
4. a política D2 é encerrada após a drenagem ou pelo limite;
5. inicia a consolidação das evidências.

Encerrar a coleta não fecha o chamado.

### 6. Consolidação

Criar uma Saga/Command padrão para consolidar o pacote de evidências.

A consolidação não deve copiar todo o conteúdo de Loki e Tempo para o banco. Deve persistir um manifesto limitado contendo:

- período da sessão;
- versões/builds envolvidos;
- linha do tempo das ações semânticas;
- chamadas HTTP relevantes;
- erros do Front;
- contagens e resumo dos logs;
- TraceIds e consultas/referências para Tempo;
- consultas/referências para Loki;
- narração/transcrição revisada;
- conclusão preliminar e lacunas encontradas;
- indicação explícita de captura completa, parcial ou inconclusiva.

Prometheus permanece agregado e não deve receber DiagnosticSessionId, UserId, TenantId ou identificadores de chamado como labels. Métricas gerais do período podem ser referenciadas apenas como contexto.

## Contexto da interface

Adicionar um contrato de contexto seguro do Front, preferencialmente gerado ou compartilhado:

- Application;
- Module;
- Screen;
- ScreenTitle;
- RouteTemplate;
- Action;
- Entity;
- RecordId;
- Field metadata;
- timestamp;
- versão/build;
- correlações técnicas.

Páginas geradas devem fornecer o contexto automaticamente. Páginas customizadas podem implementar um provedor pequeno e explícito.

Para ações arquiteturais, instrumentar pontos compartilhados, como:

- navegação da SPA;
- botões CRUD gerados;
- apiFetch;
- tratamento global de erro;
- ações declaradas por metadata.

## Proteção de dados

Reutilizar a classificação operacional existente:

- NeverCapture: senha, token, prontuário, conteúdo clínico, documentos e segredos;
- IdentifierOnly: somente identificador operacional;
- SafeMetadata: status, etapa, tipo, tamanho, presença e validação;
- UserApproved: conteúdo mostrado ao usuário e incluído somente após confirmação.

Requisitos obrigatórios:

- nenhum valor sensível por leitura indiscriminada do DOM;
- query string, headers de autenticação e payload bruto proibidos;
- retenção específica para áudio, transcrição e imagens;
- segregação por tenant;
- sessão com prazo e limite;
- auditoria de início e encerramento;
- visualização prévia para anexos voluntários;
- falha de telemetria nunca altera a operação principal.

## Estados propostos

- Draft;
- Preparing;
- Ready;
- Recording;
- Draining;
- Consolidating;
- EvidenceReady;
- Expired;
- Failed.

O estado da sessão é separado do estado do chamado.

## Modelo de dados conceitual

Manter o chamado como agregado principal e adicionar estruturas próprias, sem engordar a tabela de chamados com dezenas de colunas:

### DiagnosticSession

- Id / DiagnosticSessionId;
- ChamadoId;
- TenantId e UserId;
- ApplicationScope;
- PolicyRevision;
- status;
- início, prontidão, encerramento e expiração;
- limite e quantidade capturada;
- campos autorizados;
- resultado da prontidão.

### DiagnosticTimelineEvent

- DiagnosticSessionId;
- horário;
- tipo do evento;
- aplicativo, tela e ação;
- entidade/RecordId permitidos;
- correlações técnicas;
- metadata sanitizada e versionada.

### DiagnosticArtifact

- áudio, transcrição, imagem opcional ou outro artefato;
- localização segura;
- tipo, retenção e classificação;
- hash e tamanho;
- autorização do usuário.

### DiagnosticEvidenceBundle

- DiagnosticSessionId;
- período consolidado;
- manifesto de consultas e referências;
- resumo;
- estado da completude;
- versão do contrato.

Os nomes definitivos devem seguir a DSL e o padrão arquitetural existente.

## Custo e desempenho

### Caminho normal

- apenas verificação barata da ausência de sessão;
- sem nova chamada de rede;
- sem Activity, payload, serialização ou captura adicional;
- nenhuma alteração do intervalo global de sincronização.

### Início de diagnóstico

- uma atualização da política;
- uma consulta pequena por instância participante/revisão;
- cache local após atualização;
- custo proporcional apenas às instâncias efetivamente envolvidas.

Deve existir single-flight para impedir múltiplas consultas simultâneas da mesma revisão.

## Fases de implementação

### Fase 1 — sessão síncrona e Front

- vincular chamado e DiagnosticSessionId;
- ativar D2 pela Ajuda;
- atualização online da política;
- prontidão explícita;
- indicador persistente;
- captura de navegação, ações, HTTP e erros do Front;
- encerramento e pacote básico de referências.

### Fase 2 — continuidade assíncrona

- propagação por Saga, Inbox, Outbox, filas e Workers;
- drenagem;
- preservação seletiva de traces diagnósticos;
- consolidação Loki/Tempo.

### Fase 3 — evidências enriquecidas

- narração e transcrição;
- snapshot sanitizado da tela;
- imagem opcional com revisão;
- resumo/classificação automática;
- navegação assistida do chamado para evidências.

## Critérios de aceite

- [ ] O usuário não pode iniciar a demonstração antes de a interface informar o estado real de prontidão.
- [ ] A API aplica D2 imediatamente para uma sessão válida sem esperar o polling normal.
- [ ] O Worker atualiza a política sob demanda quando recebe revisão diagnóstica mais nova.
- [ ] O polling atual permanece como fallback e não tem seu intervalo global reduzido.
- [ ] Operações normais sem sessão não realizam nova chamada de rede.
- [ ] O Front mantém a sessão durante a navegação na mesma aba.
- [ ] Ações semânticas, chamadas HTTP e erros de Front ficam correlacionados.
- [ ] Logs e traces contêm DiagnosticSessionId, sem usá-lo como label de Prometheus.
- [ ] Operações assíncronas iniciadas durante a sessão permanecem correlacionadas na drenagem.
- [ ] Encerrar a coleta não fecha o chamado.
- [ ] A consolidação referencia Loki e Tempo sem duplicar todo o conteúdo no banco.
- [ ] Conteúdo NeverCapture não aparece em evento, log, trace, áudio transcrito ou snapshot automático.
- [ ] Falha da captura não altera o resultado da operação principal.
- [ ] Existem testes de concorrência da atualização online, expiração, limite, isolamento de tenant e falha segura.
- [ ] Existe teste de Front demonstrando um problema visual com API HTTP 200, semelhante ao caso do botão Detalhar em formulário oculto.

## Fora do escopo inicial

- gravação contínua de vídeo da tela;
- captura indiscriminada do DOM;
- envio de payload bruto;
- reduzir globalmente o intervalo de sincronização;
- criar endpoints públicos nos Workers;
- armazenar identificadores de sessão em labels de métricas;
- copiar integralmente Loki/Tempo para SQL;
- inferir autorização apenas pelo header enviado pelo navegador.

## Resultado esperado

Um chamado deixa de conter apenas uma descrição humana e passa a possuir uma reprodução orientada e correlacionada:

**fala do usuário → ação na interface → chamada técnica → trace/log → evidência consolidada**, com custo restrito ao período e ao usuário explicitamente diagnosticados.
