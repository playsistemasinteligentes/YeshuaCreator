# Sessão diagnóstica vinculada ao chamado

A Ajuda da Central fornece a mesma coleta para os aplicativos do Front compartilhado.
O chamado continua sendo o agregado principal. M000006 acrescenta duas entidades
internas, acessíveis pelos Commands de suporte: sessão limitada e manifesto. O
estado do chamado não é alterado ao iniciar ou encerrar a demonstração.

## Fluxo e prontidão

Preparar cria um DiagnosticSessionId e uma PolicyRevision, vinculados ao chamado,
ao aplicativo, tenant e usuário autenticados. A política autoriza apenas metadados
seguros por dez minutos. O Front comprova sessionStorage; o Command exige nova
verificação da API, Worker necessário, Collector, Loki e Tempo antes de Recording.
A confirmação de prontidão vale dez segundos. Uma falha deixa a sessão Preparing.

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
remove o contexto. O indicador continua durante SPA/reload e informa perda de
confirmação ou expiração. O contrato compartilhado registra navegação, CRUD, abas,
ações declaradas, chamadas autorizadas, códigos de erros e visibilidade de um
resultado. A ação pode fornecer um causationEventId à chamada e ao resultado
visual. Páginas customizadas usam `window.yeshuaFront.diagnostics.recordAction`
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
execução para o fim da drenagem quando há encerramento explícito.

A consolidação usa repositories e o runtime de saga existentes. Consulta Loki por
aplicativo, sessão, tenant e usuário, período fixo, no máximo 1.000 linhas; Tempo
por atributos de span equivalentes, no máximo vinte traces. Cada resposta é lida
como stream com teto de 2 MB. Guarda apenas contagens, TraceIds, consultas, builds,
linha do tempo, conclusão preliminar e lacunas. Falha ou truncamento produz
Partial/Inconclusive. Expiração sem encerramento nunca declara captura completa.
"Complete" significa ausência de lacunas observadas dentro desses limites, não
prova de correção do negócio ou de todos os dados do Collector. A consulta e o
manifesto continuam disponíveis por ConsultarDiagnosticoChamado e pela Ajuda da
mesma aba, inclusive depois de expirar. Não há novo pipeline de logs nem labels
diagnósticos em Prometheus. O marcador de retenção usa o mecanismo de traces
existente; sua eficácia em produção depende do Collector efetivo.

NeverCapture prevalece. Não são coletados query strings, headers, payloads,
mensagens brutas de exceção, valores de campos, conteúdo clínico, DOM, console ou
vídeo. Campos registram somente nome e classificação. EstadoJson/ManifestoJson
são NeverCapture na DSL. A narração usa a gravação e prévia/revisão do chamado já
existentes; o manifesto referencia o upload privado e a transcrição somente se
já revisados/enviados, sem copiar seu conteúdo. Áudio mantém a retenção volátil
existente de sete dias; tamanho zero/desconhecido e integridade não inspecionada
são explicitados, sem fabricar hash. Texto revisado segue a retenção do chamado;
a cópia diagnóstica não prolonga áudio nem cria outra cópia de transcrição.
Imagens/snapshot não são coletados por esta entrega. Anexos voluntários futuros
exigirão prévia, classificação e retenção explícitas.

## Ativação futura

Não houve deploy ou migration nesta tarefa. Usar o deploy oficial existente após
autorização separada. Aplicar S000010 nos aplicativos e M000006 na Central pelo
Studio/migration existente antes de executar os novos binários. Os Compose usam
a chave privada de módulos já existente e `OperationalControl:DiagnosticAuthorityBaseUrl`.
Sem chave/configuração e exportador OTLP, a captura fica sem prontidão; não há chave padrão ou nova
fonte de segredo. Collector/Loki/Tempo devem ser alcançáveis na rede privada pelos
endereços existentes (substituições de implantação em `SupportDiagnostics`).

Os testes e os limites de comprovação estão na [matriz de validação](evidencias/issue-89/VALIDATION.md).
