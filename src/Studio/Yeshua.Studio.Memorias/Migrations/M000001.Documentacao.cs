using Dominio;

namespace Yeshua.Studio.Memorias.Migrations;

// Textos constantes avaliados somente na exportacao documental da Engine.
public partial class M000001
{
    private static void DocumentarAplicativoMemorias(Documentacao d) => d
        .Descricao("Memórias organiza fotos em álbuns e produz apresentações em vídeo para o YouTube.")
        .Objetivo("Transformar uma seleção de fotografias em uma apresentação com conteúdo, trilha, destino e visibilidade escolhidos pelo usuário.")
        .MotivacaoEContexto("Use para montar vídeos de eventos, viagens ou lembranças a partir de álbuns. O caminho começa no cadastro e upload, não na solicitação de publicação isolada.")
        .FuncionamentoERegras("Use o OAuth oficial da Central para acessar o aplicativo; a API decide os direitos. Comece criando ou consultando Album. Use StarSessionUpload com entityType=Album e entityId do álbum e envie uma imagem por sessão em SendFile. O upload cria Foto e AlbumFoto. Consulte e organize os vínculos, ajuste legendas e use GirarFoto para orientar cada imagem. Consulte ConsultarModelosVideo antes de escolher modelo, música e volume. Liste as conexões YouTube; com várias, escolha explicitamente um canal. Sem conexões próprias, use a alternativa automática somente se anunciada e com visibilidade Não listado ou Público. Para conectar um canal, siga AuthorizationUrl na interface e aguarde o callback; não peça senha, código Google ou tokens no chat. SolicitarPublicacaoAlbum devolve o ID e aceita um processamento assíncrono. Consulte PublicacaoAlbum até obter o resultado: vídeo renderizado ainda não significa publicado. Se aguardar conexão, reconecte o mesmo destino e use RetomarPublicacaoYouTube. Fotos e vídeos locais são voláteis; um arquivo expirado pode exigir reenvio e outro pedido. Conhecer o código não comprova o estado atual dos dados.")
        .TermosRelacionados("álbum", "lembranças", "fotos em vídeo", "montagem", "slideshow", "apresentação", "YouTube", "publicar fotos")
        .RelacionarEntidade("Album")
        .RelacionarEntidade("Foto")
        .RelacionarEntidade("AlbumFoto")
        .RelacionarEntidade("PublicacaoAlbum")
        .RelacionarOperacao("Memorias.FileUpload.Infra.StarSessionUpload")
        .RelacionarOperacao("Memorias.Memorias.Apresentacao.ConsultarModelosVideo")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum")
        .RelacionarOperacao("Memorias.Memorias.YouTube.RetomarPublicacaoYouTube");
    private static void DocumentarEntidadeFoto(Documentacao d) => d
        .Descricao("Imagem recebida para montar os álbuns do usuário.")
        .Objetivo("Identificar a imagem usada nas apresentações e distinguir seu cadastro do arquivo disponível.")
        .MotivacaoEContexto("Use ao consultar imagens e vínculos do álbum; para enviar bytes novos, siga a sessão de upload.")
        .FuncionamentoERegras("O upload validado cria este cadastro e um AlbumFoto automaticamente. Os metadados não substituem os bytes: StorageKey identifica um arquivo volátil, que pode deixar de estar disponível. Use a sessão de upload para enviar imagens e não fabrique caminhos de armazenamento.")
        .TermosRelacionados("foto", "imagem", "fotografia")
        .RelacionarOperacao("Memorias.FileUpload.Infra.StarSessionUpload")
        .RelacionarOperacao("Memorias.FileUpload.Infra.SendFile")
        .RelacionarEntidade("AlbumFoto");
    private static void DocumentarCampoIdDaEntidadeFoto(Documentacao d) => d
        .Descricao("Identificador do cadastro da foto.")
        .FuncionamentoERegras("Recebido após o upload; não confundir com AlbumFoto.Id, que identifica o vínculo usado na rotação.")
        .RelacionarCampo("AlbumFoto", "FotoId");
    private static void DocumentarCampoStorageKeyDaEntidadeFoto(Documentacao d) => d
        .Descricao("Chave relativa do arquivo da foto no armazenamento volátil.")
        .FuncionamentoERegras("É produzida pelo upload. Não é URL pública, token ou conteúdo da imagem. Não invente ou reutilize o caminho de outro usuário.");
    private static void DocumentarCampoNomeOriginalDaEntidadeFoto(Documentacao d) => d
        .Descricao("Nome original do arquivo de imagem.")
        .FuncionamentoERegras("O upload retira diretórios e limita o nome a 300 caracteres; o nome não determina o formato real do arquivo.");
    private static void DocumentarCampoContentTypeDaEntidadeFoto(Documentacao d) => d
        .Descricao("Tipo de imagem identificado a partir dos bytes enviados.")
        .FuncionamentoERegras("O upload aceita JPEG, PNG e WebP válidos; não basta informar um MIME ou trocar a extensão do nome.");
    private static void DocumentarCampoHashArquivoDaEntidadeFoto(Documentacao d) => d
        .Descricao("Hash SHA-256 dos bytes recebidos.")
        .FuncionamentoERegras("Gerado pelo servidor para identificar o conteúdo; não é um identificador de foto nem endereço de download.");
    private static void DocumentarCampoCapturadaEmUtcDaEntidadeFoto(Documentacao d) => d
        .Descricao("Instante de captura da fotografia, quando conhecido.")
        .FuncionamentoERegras("É opcional. O upload atual não extrai essa informação e grava vazio; não invente data de captura a partir da data de envio.");
    private static void DocumentarCampoLarguraDaEntidadeFoto(Documentacao d) => d
        .Descricao("Largura da imagem em pixels, quando registrada.")
        .FuncionamentoERegras("É opcional e não é preenchida pelo upload atual; não confundir com a largura de saída do perfil de vídeo.");
    private static void DocumentarCampoAlturaDaEntidadeFoto(Documentacao d) => d
        .Descricao("Altura da imagem em pixels, quando registrada.")
        .FuncionamentoERegras("É opcional e não é preenchida pelo upload atual; não é a resolução do vídeo final.");
    private static void DocumentarCampoStatusDaEntidadeFoto(Documentacao d) => d
        .Descricao("Situação do cadastro da foto.")
        .FuncionamentoERegras("As opções são do cadastro da imagem. O upload concluído grava 2, Disponível; esse código não é o andamento da publicação do álbum.");
    private static void DocumentarEntidadeAlbum(Documentacao d) => d
        .Descricao("Álbum que organiza fotos, apresentação e visibilidade desejada para um vídeo.")
        .Objetivo("Reunir a seleção de fotos e as preferências que orientam a apresentação.")
        .MotivacaoEContexto("É o ponto de partida para preparar um vídeo e reutilizar a organização, preservando os pedidos de publicação como registros separados.")
        .FuncionamentoERegras("Crie o álbum, envie as fotos, ajuste ordem e legenda em AlbumFoto e escolha modelo, música, volume, duração e privacidade. Consulte os catálogos antes de escolher IDs. SolicitarPublicacaoAlbum cria uma publicação assíncrona; acompanhe PublicacaoAlbum, não o Status do álbum, para saber o andamento. Evite alterações durante a publicação.")
        .TermosRelacionados("álbum", "memórias", "lembranças", "montagem de fotos", "slideshow", "apresentação")
        .RelacionarEntidade("AlbumFoto")
        .RelacionarEntidade("PublicacaoAlbum")
        .RelacionarOperacao("Memorias.Memorias.Apresentacao.ConsultarModelosVideo")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum");
    private static void DocumentarCampoIdDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Identificador do álbum.")
        .FuncionamentoERegras("Obtenha na criação ou consulta de Album e use no upload e em SolicitarPublicacaoAlbum.");
    private static void DocumentarCampoTituloDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Título do álbum e referência para identificar a apresentação.")
        .FuncionamentoERegras("Escolha um título significativo. O cadastro limita a 200 caracteres; consulte o registro antes de escolher entre álbuns de nomes parecidos.");
    private static void DocumentarCampoDescricaoDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Descrição do conteúdo ou ocasião do álbum.")
        .FuncionamentoERegras("Texto opcional de até 2.000 caracteres. A descrição pode compor os metadados da publicação; confira o que deseja compartilhar no YouTube.");
    private static void DocumentarCampoPrivacidadeDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Visibilidade solicitada para o vídeo no YouTube.")
        .FuncionamentoERegras("1=Privado, 2=Não listado, 3=Público. Privado exige canal próprio conectado. O destino automático da plataforma aceita somente Não listado ou Público; não troque a escolha do usuário para contornar uma rejeição.");
    private static void DocumentarCampoSegundosPorFotoDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Tempo de exibição de cada foto, em segundos.")
        .FuncionamentoERegras("A preparação do manifesto usa pelo menos um segundo por foto. A duração total depende do número de fotos, transições e renderização.");
    private static void DocumentarCampoQualidadeVideoDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Perfil de resolução e compressão do vídeo.")
        .FuncionamentoERegras("Use os IDs das opções da ficha: 1=HD 720p, 2=Full HD 1080p, 3=4K 2160p. Um valor ausente ou zero é normalizado para o perfil padrão pelo domínio; resoluções e custo não são definidos livremente pelo cliente.");
    private static void DocumentarCampoModeloVideoDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Modelo visual da apresentação.")
        .FuncionamentoERegras("Consulte ConsultarModelosVideo e escolha o ID retornado. O modelo define movimentos e transições. Ausente ou zero usa o modelo padrão Clássico (1).")
        .RelacionarOperacao("Memorias.Memorias.Apresentacao.ConsultarModelosVideo");
    private static void DocumentarCampoMusicaIdDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Música que acompanha a apresentação.")
        .FuncionamentoERegras("0 significa sem música. Para outra escolha use ConsultarModelosVideo, confira Disponivel e preserve os créditos e a licença devolvidos. Um ID existente pode estar indisponível no armazenamento.")
        .RelacionarOperacao("Memorias.Memorias.Apresentacao.ConsultarModelosVideo");
    private static void DocumentarCampoVolumeMusicaDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Volume da trilha sonora em porcentagem.")
        .FuncionamentoERegras("Valores de 0 a 100; ausente usa 35. Volume zero silencia a trilha, enquanto MusicaId=0 escolhe uma apresentação sem música.");
    private static void DocumentarCampoStatusDaEntidadeAlbum(Documentacao d) => d
        .Descricao("Estado do cadastro do álbum.")
        .FuncionamentoERegras("As opções deste cadastro não são os códigos da saga de publicação. Para saber se está renderizando, aguardando conexão ou publicado, consulte PublicacaoAlbum.Status e Mensagem.");
    private static void DocumentarEntidadeAlbumFoto(Documentacao d) => d
        .Descricao("Vínculo de uma foto com um álbum, incluindo posição, legenda e orientação.")
        .Objetivo("Definir a sequência e a apresentação de cada foto sem alterar o arquivo original.")
        .MotivacaoEContexto("Use para ordenar, legendar ou orientar uma foto dentro de um álbum específico.")
        .FuncionamentoERegras("O upload cria o vínculo com a próxima ordem. A mesma foto e seu vínculo são registros diferentes: GirarFoto recebe o ID de AlbumFoto. A saga ordena as fotos por Ordem e usa Legenda e Rotacao no vídeo. A rotação pertence ao vínculo, não reescreve o arquivo original.")
        .TermosRelacionados("posição da foto", "ordenar fotos", "legenda", "girar imagem")
        .RelacionarCampo("Album", "Id")
        .RelacionarCampo("Foto", "Id")
        .RelacionarOperacao("Memorias.Memorias.Fotos.GirarFoto")
        .RelacionarOperacao("Memorias.FileUpload.Infra.SendFile");
    private static void DocumentarCampoIdDaEntidadeAlbumFoto(Documentacao d) => d
        .Descricao("Identificador do vínculo entre álbum e foto.")
        .FuncionamentoERegras("É o AlbumFotoId exigido por GirarFoto, não o FotoId do arquivo.");
    private static void DocumentarCampoAlbumIdDaEntidadeAlbumFoto(Documentacao d) => d
        .Descricao("Álbum ao qual esta foto foi vinculada.")
        .FuncionamentoERegras("Use o ID real do Album atual; o upload cria o vínculo para o álbum da sessão.")
        .RelacionarCampo("Album", "Id");
    private static void DocumentarCampoFotoIdDaEntidadeAlbumFoto(Documentacao d) => d
        .Descricao("Foto armazenada que será apresentada no álbum.")
        .FuncionamentoERegras("Referencia Foto.Id. O cadastro deve corresponder a um arquivo disponível; uma linha sem bytes não basta para renderizar.")
        .RelacionarCampo("Foto", "Id");
    private static void DocumentarCampoOrdemDaEntidadeAlbumFoto(Documentacao d) => d
        .Descricao("Posição da foto na sequência da apresentação.")
        .FuncionamentoERegras("A saga ordena as fotos por este valor. Use uma sequência sem empates para uma apresentação previsível; alterar a ordem é diferente de girar a imagem.");
    private static void DocumentarCampoLegendaDaEntidadeAlbumFoto(Documentacao d) => d
        .Descricao("Legenda da foto nesta apresentação.")
        .FuncionamentoERegras("Texto opcional de até 500 caracteres, usado no manifesto de renderização. Revise o que aparecerá no vídeo.");
    private static void DocumentarCampoRotacaoDaEntidadeAlbumFoto(Documentacao d) => d
        .Descricao("Orientação absoluta da foto neste álbum, em graus.")
        .FuncionamentoERegras("Aceita 0, 90, 180 ou 270. Use GirarFoto para alterar; o campo é imutável no CRUD comum e a operação pode negar alterações durante uma publicação ativa.")
        .Opcao(0, "Sem rotação")
        .Opcao(90, "90 graus")
        .Opcao(180, "180 graus")
        .Opcao(270, "270 graus")
        .RelacionarOperacao("Memorias.Memorias.Fotos.GirarFoto");
    private static void DocumentarEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Pedido de criação e envio ao YouTube de um vídeo a partir de um álbum.")
        .Objetivo("Acompanhar o aceite, as etapas e o resultado externo de um pedido de vídeo.")
        .MotivacaoEContexto("Use quando o usuário perguntar se terminou, relatar espera ou precisar recuperar uma publicação sem gerar outro pedido desnecessário.")
        .FuncionamentoERegras("SolicitarPublicacaoAlbum cria o registro e a saga. A preparação grava o manifesto; o renderizador responde pelo transporte existente; o envio ao YouTube e a finalização atualizam o pedido. O destino, privacidade, qualidade, modelo e música são registrados na solicitação. Consulte Status, Mensagem e YouTubeUrl para acompanhar. Um aceite não significa que o vídeo foi publicado.")
        .TermosRelacionados("publicação", "publicar álbum", "renderização", "vídeo", "andamento", "fila de vídeo")
        .RelacionarEntidade("Album")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum")
        .RelacionarOperacao("Memorias.Memorias.YouTube.RetomarPublicacaoYouTube")
        .RelacionarOperacao("Memorias.Memorias.YouTube.ListarConexoesYouTube");
    private static void DocumentarCampoIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Identificador do pedido de publicação.")
        .FuncionamentoERegras("É devolvido por SolicitarPublicacaoAlbum. Preserve-o para acompanhar ou chamar RetomarPublicacaoYouTube; não crie outro pedido após um timeout sem conferir o primeiro.")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum")
        .RelacionarOperacao("Memorias.Memorias.YouTube.RetomarPublicacaoYouTube");
    private static void DocumentarCampoAlbumIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Álbum que originou a publicação.")
        .FuncionamentoERegras("O pedido pertence ao álbum, tenant e usuário verificados na solicitação.")
        .RelacionarCampo("Album", "Id");
    private static void DocumentarCampoCorrelationIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Correlação atribuída ao processamento da publicação.")
        .FuncionamentoERegras("Gerada pelo servidor e devolvida na solicitação; ajuda a relacionar o pedido à saga e às evidências operacionais. Não é token de autorização.");
    private static void DocumentarCampoManifestStorageKeyDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Chave do manifesto preparado para o renderizador.")
        .FuncionamentoERegras("Preenchida pela saga em armazenamento volátil; não é JSON que o agente deva montar nem URL pública.");
    private static void DocumentarCampoVideoStorageKeyDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Chave do vídeo renderizado no armazenamento volátil.")
        .FuncionamentoERegras("É preenchida no processamento. Sua presença sozinha não comprova envio ao YouTube nem disponibilidade permanente do arquivo local.");
    private static void DocumentarCampoYouTubeVideoIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Identificador do vídeo aceito pelo YouTube.")
        .FuncionamentoERegras("É preenchido no envio ao provedor e ajuda a confirmar o resultado externo. Não confundir com PublicacaoAlbum.Id.");
    private static void DocumentarCampoYouTubeUrlDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Endereço do vídeo retornado pelo fluxo de publicação.")
        .FuncionamentoERegras("Informe ao usuário quando o estado confirmar o envio. Ter uma URL não altera a visibilidade escolhida: um vídeo privado pode exigir a conta autorizada para assistir.");
    private static void DocumentarCampoConexaoYouTubeIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Conexão de destino registrada no momento da solicitação.")
        .FuncionamentoERegras("É um campo de backend imutável; reconectar deve preservar a mesma conexão/canal. Não substitua seu valor para trocar o destino de um pedido existente.");
    private static void DocumentarCampoCanalYouTubeIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Canal YouTube fixado para este pedido.")
        .FuncionamentoERegras("O fluxo verifica que a conexão ainda corresponde ao mesmo canal. O canal não pode ser trocado na retomada.");
    private static void DocumentarCampoYouTubeCredentialTenantIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Contexto interno da credencial do canal de destino.")
        .FuncionamentoERegras("É preenchido pelo servidor e não concede ao usuário acesso a outro tenant. Não envie esse valor para simular identidade ou autorização.");
    private static void DocumentarCampoCanalStandardIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Referência interna ao destino automático reservado, quando usado.")
        .FuncionamentoERegras("Preenchida pelo servidor. O usuário escolhe entre seus canais disponíveis ou a alternativa automática anunciada, sem informar IDs internos da plataforma.");
    private static void DocumentarCampoPrivacidadeYouTubeDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Visibilidade fixada para esta publicação.")
        .FuncionamentoERegras("É copiada da escolha validada do álbum na solicitação. Não altere este campo de backend para mudar a visibilidade de um pedido já criado.");
    private static void DocumentarCampoQualidadeVideoDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Perfil de vídeo escolhido para esta publicação.")
        .FuncionamentoERegras("É registrado na solicitação e usado pelo renderizador; editar o álbum depois não reconfigura esse valor do pedido existente.");
    private static void DocumentarCampoModeloVideoDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Modelo visual registrado na solicitação.")
        .FuncionamentoERegras("É fixado no pedido e usado na preparação do manifesto.");
    private static void DocumentarCampoMusicaIdDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Trilha selecionada para a publicação.")
        .FuncionamentoERegras("É registrada na solicitação. 0 significa sem música; as demais opções exigem arquivo disponível e créditos do catálogo.");
    private static void DocumentarCampoVolumeMusicaDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Volume da trilha fixado para o pedido.")
        .FuncionamentoERegras("Porcentagem de 0 a 100, convertida em fator de áudio na renderização.");
    private static void DocumentarCampoMensagemDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Mensagem de progresso ou orientação da última etapa.")
        .FuncionamentoERegras("Leia junto do Status. Pode indicar arquivo ausente, configuração pendente, necessidade de reconexão ou falha; não derive a causa somente do código numérico.");
    private static void DocumentarCampoSolicitadaEmUtcDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Instante UTC em que o pedido foi registrado.")
        .FuncionamentoERegras("É definido pelo servidor; a solicitação mantém intervalo mínimo de cinco minutos entre pedidos do mesmo álbum.");
    private static void DocumentarCampoPublicadaEmUtcDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Instante UTC em que o envio ao YouTube foi registrado.")
        .FuncionamentoERegras("É opcional até o envio concluir. Data ausente não é uma estimativa de conclusão.");
    private static void DocumentarCampoStatusDaEntidadePublicacaoAlbum(Documentacao d) => d
        .Descricao("Etapa efetiva do processamento da publicação.")
        .FuncionamentoERegras("A lista de valores retornados descreve os estados gravados pela saga. A lista de opções é a do cadastro legado. Ao filtrar a leitura por um estado da saga, use o código do estado retornado. Consulte também Mensagem e YouTubeUrl. Um vídeo renderizado ainda não foi publicado. Se aguardar conexão, resolva a conexão antes de retomar. Em caso de falha, consulte a mensagem antes de repetir a operação. Um código desconhecido não indica conclusão.")
        .ValorRetornado(10, "Solicitada")
        .ValorRetornado(20, "Manifesto preparado")
        .ValorRetornado(30, "Renderização solicitada")
        .ValorRetornado(40, "Vídeo renderizado")
        .ValorRetornado(45, "Aguardando configuração ou conexão YouTube")
        .ValorRetornado(50, "Publicada no YouTube")
        .ValorRetornado(60, "Finalizada")
        .ValorRetornado(90, "Falha");
    private static void DocumentarEntidadeCanalStandard(Documentacao d) => d
        .Descricao("Cadastro global interno de canais da plataforma usados como destino automático.")
        .Objetivo("Atender internamente a alternativa automática de destino, preservando o proprietário da credencial.")
        .MotivacaoEContexto("Só o fluxo de reserva da plataforma usa este cadastro global; não é um tenant standard de configurações copiáveis.")
        .FuncionamentoERegras("É interno ao caso de uso ReservarCanalStandard. O serviço escolhe canais ativos e reserva o destino; não é uma conexão que o cliente possa cadastrar ou indicar pelo ID. Sua visibilidade continua interna. Para o fluxo público, consulte PublicacaoAutomaticaDisponivel em ListarConexoesYouTube.")
        .TermosRelacionados("canal automático", "canal da plataforma");
    private static void DocumentarCampoIdDaEntidadeCanalStandard(Documentacao d) => d
        .Descricao("Identificador interno de um canal da plataforma.")
        .FuncionamentoERegras("Usado somente pela reserva interna; não é opção livre do cliente.");
    private static void DocumentarCampoCanalIdDaEntidadeCanalStandard(Documentacao d) => d
        .Descricao("Identificador do canal YouTube administrado pela plataforma.")
        .FuncionamentoERegras("A reserva interna fixa esse canal no pedido automático.");
    private static void DocumentarCampoConexaoYouTubeIdDaEntidadeCanalStandard(Documentacao d) => d
        .Descricao("Conexão autorizada que atende este canal interno.")
        .FuncionamentoERegras("É gerida pela plataforma e não deve ser exposta como credencial do usuário.");
    private static void DocumentarCampoCredencialTenantIdDaEntidadeCanalStandard(Documentacao d) => d
        .Descricao("Tenant proprietário da credencial interna.")
        .FuncionamentoERegras("É contexto do serviço para acessar o canal da plataforma, não autorização delegada ao cliente.");
    private static void DocumentarCampoAtivoDaEntidadeCanalStandard(Documentacao d) => d
        .Descricao("Indica se o canal participa da escolha automática.")
        .FuncionamentoERegras("A reserva considera somente canais ativos; não deve ser alterado por chamadas públicas de aplicativo.");
    private static void DocumentarCampoTotalReservasDaEntidadeCanalStandard(Documentacao d) => d
        .Descricao("Contador interno de reservas do canal.")
        .FuncionamentoERegras("É atualizado pela reserva para distribuir pedidos, não é quantidade de vídeos confirmados no YouTube.");
    private static void DocumentarCampoUltimaReservaEmUtcDaEntidadeCanalStandard(Documentacao d) => d
        .Descricao("Instante UTC da última reserva do canal.")
        .FuncionamentoERegras("É preenchido pela operação interna de reserva.");
}
