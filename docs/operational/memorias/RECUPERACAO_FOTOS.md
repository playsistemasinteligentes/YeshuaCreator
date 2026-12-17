# Recuperação das fotos a partir do vídeo

Implementação de 16/12/2026. Escopo revisto com o operador em 17/12/2026.

## Decisão: somente o YouTube como origem permanente

O operador confirmou que fotos e MP4 locais poderão ser removidos juntos.
O YouTube deve ser a única cópia permanente; não introduzir armazenamento
permanente de MP4 em outro serviço. O arquivo local é apenas um atalho enquanto
existir, e os arquivos necessários à recuperação continuam temporários.

**A recuperação automática após essa limpeza total ainda não está implementada
nem validada.** A versão atual extrai fotos de MP4 local ou enviado pelo usuário;
o envio manual não satisfaz o objetivo de recuperação automática pelo YouTube.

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

O aceite da etapa automática exige recuperar um álbum sem fotos nem MP4 local,
usando somente a publicação vinculada, inclusive conforme a privacidade do vídeo
e o canal próprio ou standard. Até validar uma obtenção autorizada e suportada
do vídeo, essa etapa permanece pendente; não anunciar recuperação garantida após
limpeza total. A extração e a aplicação já existentes continuam na mesma saga
e no mesmo container de mídia, sem necessidade de infraestrutura paralela.

## Uso na tela

1. Abra o álbum ou clique em **Atualizar fotos**. A verificação acontece nessa
   ação, sem consultas automáticas periódicas.
2. Se houver arquivos ausentes e uma publicação com mapa de recuperação,
   aparece **Recuperar fotos ausentes**. Confirme a publicação indicada.
3. O pedido fica em processamento. Use **Atualizar fotos** para consultar o
   resultado. As imagens recuperadas recebem a identificação **Recuperada do vídeo**.
4. Se o MP4 local também expirou, envie o MP4 correspondente à publicação,
   sem edição, obtido por uma forma autorizada. A tela envia partes de 4 MB;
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

O vídeo deve conservar a duração e a taxa de frames capturadas. A validação
recusa arquivos incompatíveis, mas não identifica semanticamente a cena: o
usuário deve selecionar o vídeo correto. Um download em outra resolução pode
ter menos detalhes. Não existe download automático do audiovisual do YouTube.
O link de reprodução, isoladamente, não substitui o acesso ao MP4.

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
