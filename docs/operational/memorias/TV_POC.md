# Memórias TV: prova de conceito dos players (issue #133)

Esta etapa testa reprodução, separadamente, no player incorporado oficial do
YouTube e em `video` HTML5. A página é um experimento estático no Front Central,
em `/tv-poc/`; não é a rota definitiva da TV e não implementa pareamento,
controle remoto pelo celular ou fila. Não altera publicações existentes nem
armazena, renderiza ou distribui mídia. A URL só ficará disponível no servidor
após a publicação do Front que contém esta alteração.

## Preparação e execução

1. Disponibilize uma versão HTTPS da página e abra `/tv-poc/` no navegador da TV.
2. Tenha um ID de vídeo YouTube próprio ou autorizado, com incorporação
   permitida, e uma URL HTTPS autorizada de MP4 H.264/AAC suficientemente durável
   para o teste. Não use mídia privada sem autorização. A página não fornece
   esses materiais nem renova URL expirada. Evite copiar URLs assinadas para
   registros ou capturas; a URL é usada pelo navegador para buscar o vídeo.
3. Em cada seção, informe a referência e abra o respectivo player. Teste um de
   cada vez, fechando-o antes de iniciar o outro. O YouTube recebe `loop=1` e
   `playlist` com o mesmo ID; o MP4 usa o atributo `loop` do navegador. Verifique
   visualmente cada ciclo completo e, no YouTube, anúncios e restrições. A
   mensagem de abertura não comprova que a mídia está sendo reproduzida.
4. Tente reprodução automática com áudio, interação inicial, pausa/retomada,
   tela cheia e navegação com setas e seleção. Registre qualquer bloqueio e a
   alternativa disponível. Execute pelo menos três ciclos por player e um ensaio
   prolongado de oito horas, observando travamentos, buffering, reconexão e
   memória quando o aparelho expuser essa informação. Falta de instrumento
   para medir memória deve ser registrada, não considerada um resultado positivo.
5. Registre os resultados por player e por aparelho. Sucesso em um player não
   prova o outro; a reprodução em navegador de desktop não homologa Smart TV.

## Matriz de evidências

Copie uma linha por aparelho e player; inclua data, tempo, resultado e evidência
sanitizada. Não registre URLs assinadas, credenciais ou conteúdo particular.

| Fabricante/modelo | Sistema e versão do browser | Player e mídia autorizada (identificação não secreta) | HTTPS | Autoplay/áudio | Tela cheia | Controle remoto | 3 ciclos | 8 h, memória/buffering/reconexão | Falhas e alternativas |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Samsung/Tizen — pendente | Pendente | YouTube / MP4 — testar separadamente | Pendente | Pendente | Pendente | Pendente | Pendente | Pendente | Não testado |
| LG/webOS — pendente | Pendente | YouTube / MP4 — testar separadamente | Pendente | Pendente | Pendente | Pendente | Pendente | Pendente | Não testado |
| Android/Google TV — pendente | Pendente | YouTube / MP4 — testar separadamente | Pendente | Pendente | Pendente | Pendente | Pendente | Pendente | Não testado |

## Continuação

O refinamento da issue coloca a homologação desta prova antes da implementação
completa. Registrar os resultados e decidir quais players e aparelhos suportar
antes de desenvolver o pareamento e o controle. O MVP acordado inclui fila
simples de álbuns (A-B-C-A, edição e álbum único), resolução autorizada de
referências opacas e polling sem sobreposição; playlists salvas e agendamento
ficam fora. A prova não demonstra isolamento, segurança do pareamento, carga,
latência de comandos ou funcionamento da fila. A URL curta definitiva, contrato
do fornecedor, política de retomada e limites operacionais seguem por definir.

## Checkpoint local de 2026-12-17

No checkout baseado em `ee128324ac5542704b11ca7a819d00da65afa717`, a página
foi preparada e o Front Central compilou com .NET 8 sem erros ou avisos. O teste
`node tests/Front/Memorias/tv-poc.cjs` passou para validação de entradas e
separação dos players; uma instância local do Front respondeu HTTP 200 para a
página e seu JavaScript. Essas verificações não reproduziram mídia nem exercitaram
TVs, codecs, autoplay, áudio, anúncios, tela cheia, ciclos ou estabilidade.
Nenhuma migration, operação de negócio ou deploy foi executado. A publicação
da branch e o registro remoto na issue não foram verificados neste checkpoint.
