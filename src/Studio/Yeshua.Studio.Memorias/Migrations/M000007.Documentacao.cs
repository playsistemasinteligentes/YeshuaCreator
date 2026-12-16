using Dominio;

namespace Yeshua.Studio.Memorias.Migrations;

public sealed partial class M000007
{
    private const string DescricaoDoMetodoConsultarModelosVideo = "Consulta os modelos de vídeo e o catálogo de músicas disponíveis para montar a apresentação de um álbum. Não altera dados nem publica vídeos.";

    private static void DocumentarMetodoConsultarModelosVideo(Documentacao d) => d
        .Descricao(DescricaoDoMetodoConsultarModelosVideo)
        .Objetivo("Oferecer escolhas válidas de modelo e trilha, com procedência, licença e disponibilidade.")
        .MotivacaoEContexto("Use antes de configurar a aparência e o áudio do álbum, evitando IDs inventados ou faixas ausentes.")
        .FuncionamentoERegras("Use antes de preencher ModeloVideo e MusicaId no álbum. Modelos trazem ID, nome, movimento, transição e música sugerida; a sugestão não autoriza trocar a escolha do usuário. Musicas trazem título, autor, licença, fontes e créditos. Confira Disponivel, pois uma música conhecida no catálogo pode estar sem arquivo no servidor. MusicaId=0 significa sem música. A consulta não muda o álbum nem inicia renderização.")
        .TermosRelacionados("modelos de vídeo", "tema da apresentação", "trilha sonora", "músicas", "transições", "licença de música")
        .RelacionarEntidade("Album")
        .RelacionarCampo("Album", "ModeloVideo")
        .RelacionarCampo("Album", "MusicaId")
        .RelacionarOperacao("Memorias.Memorias.Albuns.SolicitarPublicacaoAlbum");
    private static void VincularParametrosDeConsultarModelosVideo(UseCaseGroup commands)
    {
        commands.ParametroSaida("Modelos").Documentacao(DocumentarParametroModelosDePresentationOutput);
        commands.ParametroSaida("Musicas").Documentacao(DocumentarParametroMusicasDePresentationOutput);
        commands.ParametroSaida("Modelos.Id").Documentacao(DocumentarParametroModelosIdDePresentationOutput);
        commands.ParametroSaida("Modelos.Nome").Documentacao(DocumentarParametroModelosNomeDePresentationOutput);
        commands.ParametroSaida("Modelos.Movimento").Documentacao(DocumentarParametroModelosMovimentoDePresentationOutput);
        commands.ParametroSaida("Modelos.Transicao").Documentacao(DocumentarParametroModelosTransicaoDePresentationOutput);
        commands.ParametroSaida("Modelos.MusicaSugeridaId").Documentacao(DocumentarParametroModelosMusicaSugeridaIdDePresentationOutput);
        commands.ParametroSaida("Musicas.Id").Documentacao(DocumentarParametroMusicasIdDePresentationOutput);
        commands.ParametroSaida("Musicas.Titulo").Documentacao(DocumentarParametroMusicasTituloDePresentationOutput);
        commands.ParametroSaida("Musicas.Autor").Documentacao(DocumentarParametroMusicasAutorDePresentationOutput);
        commands.ParametroSaida("Musicas.Categoria").Documentacao(DocumentarParametroMusicasCategoriaDePresentationOutput);
        commands.ParametroSaida("Musicas.Licenca").Documentacao(DocumentarParametroMusicasLicencaDePresentationOutput);
        commands.ParametroSaida("Musicas.UrlFonte").Documentacao(DocumentarParametroMusicasUrlFonteDePresentationOutput);
        commands.ParametroSaida("Musicas.UrlLicenca").Documentacao(DocumentarParametroMusicasUrlLicencaDePresentationOutput);
        commands.ParametroSaida("Musicas.Creditos").Documentacao(DocumentarParametroMusicasCreditosDePresentationOutput);
        commands.ParametroSaida("Musicas.Disponivel").Documentacao(DocumentarParametroMusicasDisponivelDePresentationOutput);
    }
    private static void DocumentarParametroModelosDePresentationOutput(Documentacao d) => d
        .Descricao("Modelos visuais disponíveis no catálogo.")
        .FuncionamentoERegras("Escolha um item pelo nome e envie seu ID no campo Album.ModeloVideo.")
        .RelacionarCampo("Album", "ModeloVideo");
    private static void DocumentarParametroModelosIdDePresentationOutput(Documentacao d) => d
        .Descricao("Identificador do modelo visual.")
        .FuncionamentoERegras("Copie para Album.ModeloVideo; não use o índice da posição na lista.");
    private static void DocumentarParametroModelosMovimentoDePresentationOutput(Documentacao d) => d
        .Descricao("Movimento aplicado às fotos pelo modelo.")
        .FuncionamentoERegras("Informação do catálogo; não envie uma expressão livre para substituir o motor de renderização.");
    private static void DocumentarParametroModelosMusicaSugeridaIdDePresentationOutput(Documentacao d) => d
        .Descricao("Sugestão de trilha para este modelo.")
        .FuncionamentoERegras("Confira a disponibilidade da música e a escolha do usuário; a sugestão não altera automaticamente o álbum.");
    private static void DocumentarParametroModelosNomeDePresentationOutput(Documentacao d) => d
        .Descricao("Nome do modelo para escolha do usuário.")
        .FuncionamentoERegras("O texto explica o tema, mas a gravação usa o Id do item.");
    private static void DocumentarParametroModelosTransicaoDePresentationOutput(Documentacao d) => d
        .Descricao("Transição usada pelo modelo entre as fotos.")
        .FuncionamentoERegras("É definida pelo modelo; não é um campo independente de configuração no álbum atual.");
    private static void DocumentarParametroMusicasAutorDePresentationOutput(Documentacao d) => d
        .Descricao("Autor ou artista da música.")
        .FuncionamentoERegras("Preserve a autoria nos créditos da publicação.");
    private static void DocumentarParametroMusicasCategoriaDePresentationOutput(Documentacao d) => d
        .Descricao("Categoria descritiva da faixa.")
        .FuncionamentoERegras("Ajuda a escolher o estilo da apresentação; não é ID de modelo ou licença.");
    private static void DocumentarParametroMusicasCreditosDePresentationOutput(Documentacao d) => d
        .Descricao("Texto de atribuição da música.")
        .FuncionamentoERegras("Deve ser preservado no fluxo de publicação, sem remover autoria ou licença.");
    private static void DocumentarParametroMusicasDePresentationOutput(Documentacao d) => d
        .Descricao("Músicas do catálogo com licença e disponibilidade.")
        .FuncionamentoERegras("Para usar uma faixa, confira Disponivel e preserve seus créditos. O valor especial MusicaId=0 significa sem música e não exige um item nesta lista.")
        .RelacionarCampo("Album", "MusicaId");
    private static void DocumentarParametroMusicasDisponivelDePresentationOutput(Documentacao d) => d
        .Descricao("Indica se o arquivo musical foi encontrado no servidor.")
        .FuncionamentoERegras("Escolha outra música ou sem música se false; conhecer o ID não prova disponibilidade do arquivo.");
    private static void DocumentarParametroMusicasIdDePresentationOutput(Documentacao d) => d
        .Descricao("Identificador da música no catálogo.")
        .FuncionamentoERegras("Use em Album.MusicaId somente se a faixa estiver disponível.");
    private static void DocumentarParametroMusicasLicencaDePresentationOutput(Documentacao d) => d
        .Descricao("Licença informada para a faixa.")
        .FuncionamentoERegras("Respeite os termos e créditos retornados; não prometa ausência de obrigações de atribuição.");
    private static void DocumentarParametroMusicasTituloDePresentationOutput(Documentacao d) => d
        .Descricao("Título da faixa.")
        .FuncionamentoERegras("Use para apresentar a opção ao usuário, preservando o ID para gravar.");
    private static void DocumentarParametroMusicasUrlFonteDePresentationOutput(Documentacao d) => d
        .Descricao("Fonte original da faixa.")
        .FuncionamentoERegras("Referência de procedência, não o endpoint autenticado de prévia do aplicativo.");
    private static void DocumentarParametroMusicasUrlLicencaDePresentationOutput(Documentacao d) => d
        .Descricao("Referência dos termos da licença.")
        .FuncionamentoERegras("Consulte quando necessário para orientar o uso; não substitui o crédito informado.");
}
