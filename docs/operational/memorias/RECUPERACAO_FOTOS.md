# Recuperação das fotos a partir do vídeo

Implementação de 16/12/2026. Escopo revisto com o operador em 17/12/2026.

A extensão de download descrita abaixo ainda não foi implantada. O registro de deploy
ao final corresponde à versão anterior, sem esses dois provedores.

## Decisão: somente o YouTube como origem permanente

O operador confirmou que fotos e MP4 locais poderão ser removidos juntos.
O YouTube deve ser a única cópia permanente; não introduzir armazenamento
permanente de MP4 em outro serviço. O arquivo local é apenas um atalho enquanto
existir, e os arquivos necessários à recuperação continuam temporários.

O caminho sem API oficial já foi implementado e ligado à recuperação para
publicações públicas/não listadas (50/60). Sem MP4 local, o mesmo renderer tenta
obter o vídeo pelo `yt-dlp`, conferindo ID e canal imutáveis da publicação.
O download usa o disco temporário da tentativa, termina a extração e é removido;
nenhuma mídia permanente foi acrescentada fora do YouTube.

O cliente da API oficial também foi implementado, mas ainda depende de consentimento
de portabilidade e validação real com uma conta elegível. Vídeos privados não
usam o caminho anônimo nem cookies de navegador. A API oficial é, nesta etapa,
uma entrada operacional separada, não um fallback automático do botão da tela.

A autorização atual de upload/consulta do canal não entrega um MP4 para download.
A [YouTube Data API](https://developers.google.com/youtube/data/reference/rest/v3/videos)
não declara um método de download de vídeo. As
[políticas da API](https://developers.google.com/youtube/terms/developer-policies#e.-handling-youtube-data-and-content)
também exigem aprovação prévia por escrito para download do audiovisual por
clientes da API. Não tratar o link de reprodução como URL de arquivo nem
reutilizar cookies de navegador como credencial de produção.

A [Data Portability API](https://developers.google.com/data-portability/schema-reference/youtube)
oferece exportação oficial de vídeos, com autorização e aprovação próprias,
mas sua disponibilidade depende da região da conta. Na
[lista publicada pelo Google](https://support.google.com/accounts/answer/14452558?hl=pt-BR),
o Brasil não está entre as regiões atendidas. Não considerar essa integração
disponível para nossas contas sem confirmação efetiva.

O caminho direto foi ensaiado localmente com o vídeo próprio da Irena
`XsgvyIglPZU`: download de 216.650 bytes e extração de JPEG de 59.047 bytes
com FFmpeg real, usando somente arquivos temporários. Isso não garante que todo
vídeo será acessível: mudança de privacidade, remoção, bloqueio ou limite do
YouTube pode impedir o download. A recuperação completa de álbum real pelas
filas e a obtenção pela API oficial ainda exigem homologação.

## Uso na tela

1. Abra o álbum ou clique em **Atualizar fotos**. A verificação acontece nessa
   ação, sem consultas automáticas periódicas.
2. Se houver arquivos ausentes e uma publicação com mapa de recuperação,
   aparece **Recuperar fotos ausentes**. Confirme a publicação indicada.
3. O pedido fica em processamento. Use **Atualizar fotos** para consultar o
   resultado. As imagens recuperadas recebem a identificação **Recuperada do vídeo**.
4. Sem MP4 local, publicações públicas/não listadas oferecem a tentativa de
   recuperação pelo YouTube. O envio do MP4 correspondente, sem edição e obtido
   de forma autorizada, continua disponível. Para privados, é necessário o MP4
   ou a obtenção operacional pela API oficial. O envio usa partes de 4 MB;
   a API aceita até 8 MB por parte e 2 GB no arquivo completo.
5. O histórico permite escolher outra publicação do mesmo álbum. Somente as
   fotos ausentes e presentes no mapa dessa publicação entram no pedido.

Fotos existentes não são regravadas. Ordem, legenda e vínculos são mantidos.
Uma foto que reapareça antes da aplicação é preservada. O processo pode recuperar
apenas parte do álbum; as ausências restantes continuam sendo informadas.

## Qualidade e disponibilidade

A imagem recuperada é um JPEG extraído de um frame central da apresentação,
fora dos fades atuais. Compressão, resolução, cortes e efeitos presentes no
vídeo continuam na imagem. A rotação manual capturada é desfeita para que a
orientação atual do vínculo não seja aplicada duas vezes. Não há promessa de
qualidade original, remoção de efeitos, aumento de detalhes ou backup de fotos.

O vídeo deve conservar a duração capturada e ter taxa de frames válida. Uma taxa
convertida é aceita, inclusive ao enviar um MP4 exportado pelo Google, porque os
pontos de extração são tempos derivados do mapa original. IDs e canal são
conferidos no download; um envio manual ainda depende da escolha do vídeo correto.
Outra resolução ou compressão pode reduzir detalhes. O link de reprodução é
resolvido pelo provedor de download, nunca tratado como URL direta de MP4.

## Os dois provedores Python

Ambos estão em `infra/Memorias/DockerCompose/media-renderer/app`, no container
existente. `direct_download.py` usa `yt-dlp[default]==2026.12.12`, sem configurações
globais, plugins externos, cookies, proxies alternativos ou repetição automática.
Node 24 e EJS são dependências incluídas nessa imagem; não há serviço Node separado.
IDs e canal vêm do repository e do manifesto, não de parâmetros de URL do usuário.
Privados falham com necessidade de autorização; bloqueios do provedor não provocam
troca de conta/IP. Há limite de 2 GB, prazo padrão de 10 minutos, socket de 20 s
e um único fragmento por vez. O processo de download é encerrado ao exceder os
limites. Downloads não são guardados entre tentativas de extração.

`portability.py` implementa os endpoints oficiais de iniciar exportação e consultar
seu estado. Consulta pendente devolve `IN_PROGRESS`, sem loop por horas/dias. O
operador conserva o `jobId` e consulta novamente após o intervalo recomendado pelo
Google (5–60 minutos), sem reiniciar a exportação. Quando pronta, o cliente baixa
as partes ZIP em blocos de 64 KB, com limite global de bytes. Procura o ID exato
do vídeo em CSV com `Video ID`/`Channel ID` e em nome de MP4 identificado por ID;
não adivinha a associação por título. Aceita nomes `ID.mp4`, `titulo[ID].mp4` ou
`titulo-ID.mp4`. Outro layout de exportação é recusado até validação explícita.
Sem `extractall`, sem gravações nos caminhos trazidos pelo ZIP e sem sobrescrever
o vídeo existente. O bearer só vai à API; URLs assinadas Cloud Storage não recebem
o token e não aparecem nos resultados. Exportações maiores que os limites,
diretórios centrais além dos limites ou arquivos sem correspondência inequívoca
são recusados.

### Entrada operacional no mesmo container

O módulo `app.download_cli` oferece `direct`, `api-start`, `api-status` e
`api-download`. Não é um endpoint público. O operador deve obter ID da publicação,
ID do vídeo, canal, FPS e total de frames dos registros correspondentes; não
usar valores de outro álbum. Os comandos de download validam o vídeo e gravam
somente `volatile/memorias/publicacoes/<id>/video.mp4` caso esse arquivo não exista.
Esse MP4 é volátil, tem metadado de criação e passa a ser usado pelo fluxo normal
de recuperação. A tentativa automática da saga não precisa desta etapa manual.

Exemplo sem API oficial (substitua referências pelo mesmo registro publicado):

```sh
python -m app.download_cli direct --publication-id 123 --video-id VIDEO_ID_11 \
  --channel-id UC_CANAL_DE_24_CARACTERES --visibility unlisted --fps 30 --total-frames 480
```

Para a API, habilite a Data Portability API no projeto Google, obtenha a aprovação
e confirme a elegibilidade regional. Solicite consentimento próprio para
`https://www.googleapis.com/auth/dataportability.youtube.unlisted_videos`
(ou `public_videos`/`private_videos` conforme o vídeo). Não misture com escopos
de upload, `openid` ou identidade; `include_granted_scopes` deve ser falso. O
consentimento não foi acrescentado à tela atual de conexão do canal.

Cada comando `api-*` lê pelo stdin um JSON com `accessToken` e `scopes` do grant
de portabilidade. Use o gerenciador privado autorizado para entregá-lo ao processo;
não coloque token na linha de comando, exemplo versionado ou manifesto. Um token
expirado exige renovação/autorização pelo titular, fora do worker de extração.

```sh
python -m app.download_cli api-start --resource youtube.unlisted_videos
python -m app.download_cli api-status --resource youtube.unlisted_videos --job-id JOB_ID
python -m app.download_cli api-download --resource youtube.unlisted_videos --job-id JOB_ID \
  --publication-id 123 --video-id VIDEO_ID_11 --channel-id UC_CANAL_DE_24_CARACTERES \
  --fps 30 --total-frames 480
```

São chamadas separadas, cada uma com seu JSON de credencial pelo stdin. A saída
contém somente estado, ID do job ou referência de storage; não há token ou URL
assinada. `api-download` termina com código 75 se o Google ainda está preparando
a exportação. Não há renovação implícita, novo cofre ou reenvio de uma exportação.

Fontes: [yt-dlp/EJS](https://github.com/yt-dlp/yt-dlp/wiki/EJS),
[métodos de portabilidade](https://developers.google.com/data-portability/user-guide/methods),
[regras do OAuth separado](https://developers.google.com/data-portability/user-guide/configure-oauth).

Validação local desta extensão em 17/12: 218 testes de negócio aprovados, 47
testes de mídia/provedores aprovados (suíte de 46 mais o teste adicional de
materialização/arquivo existente), tela de recuperação em 1366 e 375 px,
compilação do Studio com zero erros e o download/extrator real descrito acima.
O cliente oficial usa respostas HTTP e ZIPs sintéticos nos testes; não houve
exportação Google real. A máquina de desenvolvimento não tem CLI/daemon Docker,
portanto a nova imagem ainda precisa de build e ensaio na próxima publicação.
Não houve alteração de serviços, credenciais ou dados no servidor nesta extensão.

Fotos, vídeos, manifestos e partes de upload permanecem no armazenamento
**volátil**, sob a política de limpeza existente. A funcionalidade não preserva
mídia indefinidamente. Publicações anteriores sem mapa não recebem recuperação
por inferência ou detecção de cenas.

## Persistência mínima

A migration **M000009** é aditiva, sem recriar o banco:

| Campo | Finalidade |
| --- | --- |
| PublicacaoAlbum.MapaRecuperacao | Snapshot interno imutável por publicação |
| Album.FotosAusentes | Última contagem observada; NULL significa não verificado |
| Album.FotosVerificadasEmUtc | Data da consulta dos arquivos |
| Foto.PublicacaoRecuperacaoId | Origem da imagem recuperada |

O mapa v1 usa cabeçalho binário de 16 bytes, quatro bytes por ID de foto e,
somente quando necessário, dois bits de rotação por foto. FPS, frames por foto
e frame de referência são comuns ao lote. Base64 permite usar o varchar(max)
já suportado pela DSL: 5.356 caracteres para mil fotos sem rotação, 5.688 com
rotações. Não há linhas adicionais por frame ou cópias de imagens no banco.

`Column.ReadOnDemand` evita buscar o mapa nos SELECTs comuns gerados. Os campos
internos não entram nos comandos/DTOs públicos; repositories próprios consultam
o mapa apenas nesse fluxo. Alterar o álbum não altera mapas de publicações
anteriores; nova publicação captura outra referência. A retomada de preparação
reutiliza ordem, tempo e rotações já capturados.

## Caminho operacional

`RecuperarFotosAlbum` valida dono, referências e origem, trava o álbum na
transação e registra `RecuperarFotosAlbumSaga`. O primeiro step usa a Outbox
existente; o transportador envia `app.tasks.recover_photos` ao Celery.

| Trecho | Contrato |
| --- | --- |
| Pedido | media.album.photos.recover.requested |
| Fila de trabalho | media.album.photos.recover.outbox |
| Routing key | media.album.photos.recover |
| Retorno | media.album.photos.recover.completed / failed |
| Fila de retorno | media.album.photos.recovered.inbox |

O Python valida caminhos e vídeo, extrai uma imagem por vez, publica arquivos
atomicamente sem overwrite e devolve o resultado pelo RabbitMQ. A Inbox valida
tipo, correlação, saga e escopo. O segundo step aplica os arquivos por repository,
atualizando Foto e sua sessão yFileUpload na transação da saga. Não há SQL no
renderer ou nos receivers, novas credenciais nem acesso entre tenants.

ACK antecipado, concorrência 1 e política sem retry automático do Celery são
preservados. A tela bloqueia outro pedido enquanto existir recuperação ativa.
Falha terminal permite novo pedido; a interrupção do processo depois do ACK
segue os mecanismos operacionais de diagnóstico/retomada de saga existentes.

## Validação e publicação

Validação local usa fotos/vídeos sintéticos e serviços simulados: codec,
propriedade, ausência versus erro de I/O, seleção somente de ausentes, concorrência,
aplicação sem overwrite, envio em partes, extração FFmpeg, rotas Celery e tela
em 1366 px e 375 px. O parser de ffprobe tem testes isolados; o teste local de
extração usa FFmpeg real. SQL/RabbitMQ/ffprobe do container completo ainda exigem
ensaio no ambiente de implantação, sem usar dados reais como fixture destrutiva.

### Publicação e verificações de 17/12/2026

O código da PR #134 foi integrado e publicado no commit
`7cbcb8d3e87c4b3edfaa36c89014a3abca880eae`, pelas entradas oficiais:

- Memórias: `memorias-photo-recovery-20261217-01`, concluído com sucesso;
- Central/tela: `memorias-photo-recovery-20261217-central-01`, concluído com sucesso.

Verificações realizadas no servidor:

- Ledger do Memórias contém M000009; os quatro campos novos existem.
- Os grants `memorias.foto.consultar` e `memorias.foto.recuperar` estão ativos
  na projeção da Central, com origem na migration 9.
- API e Worker do Memórias responderam Healthy com o SHA publicado.
- As filas de pedido e retorno de recuperação têm um consumidor cada, sem
  mensagens prontas ou não confirmadas na consulta; renderização também ativa.
- O renderer registra as duas tarefas, mantém ACK antecipado e prefetch 1.
- FFmpeg e ffprobe reais extraíram um JPEG de um vídeo sintético em diretório
  temporário, com metadado de criação. A segunda execução preservou o arquivo.
- As novas rotas retornaram 401 sem autenticação. Os arquivos da tela nas duas
  instâncias da Central coincidem com os arquivos publicados; HTTP público 200.

Essas provas não incluem recuperação completa de um álbum real pelas filas nem
download do YouTube. O álbum de teste da Irena (tenant 12, álbum 3, publicação 1)
permaneceu publicado e sem mapa, pois antecede a feature. Uma nova publicação
enquanto suas fotos existirem é necessária para capturar o mapa; não foi feita
republicação ou limpeza dos arquivos desse álbum durante a validação.

O número global ainda é 1.0.42: o workflow Global release da PR #134 terminou
com startup_failure antes de iniciar jobs. O deploy acima foi confirmado pelo
SHA, sem inventar uma nova versão numérica ou alterar o versionamento à mão.

Ao publicar, API e Worker precisam da M000009 e da projeção de autorização da
Central pelo fluxo de migration existente. O renderer Docker precisa ser
reconstruído junto, para consumir também a fila de recuperação. Não publicar
somente o Front. Nenhuma migration ou limpeza deve ser disparada pelo startup.
