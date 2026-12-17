using Dominio;

namespace Yeshua.Studio.Memorias.Migrations;

public sealed partial class M000009
{
    private static void DocumentarMetodoConsultarDisponibilidadeFotos(Documentacao d) => d
        .Descricao("Verifica sob demanda quais arquivos de fotos do album ainda existem.")
        .Objetivo("Identificar fotos expiradas e a possibilidade de recuperacao a partir de uma publicacao.")
        .FuncionamentoERegras("Exige o dono do album no tenant atual. AlbumId identifica o album; PublicacaoAlbumId zero escolhe a ultima publicacao com mapa, ou informe uma publicacao desse album. Verifica somente os arquivos relacionados, sem ler pixels nem baixar videos. FotosAusentes e a contagem observada, FotosRecuperaveis considera apenas fotos ausentes presentes no mapa. VideoDisponivel informa se o MP4 local existe. A verificacao grava apenas a contagem e a data no album; falha de I/O nao significa arquivo excluido. EmRecuperacao e RecuperacaoFalhou refletem a saga no escopo atual. FotosRecuperadas identifica imagens derivadas do video. Nao ha polling nem varredura de todos os albuns.")
        .RelacionarEntidade("Album").RelacionarEntidade("Foto").RelacionarEntidade("PublicacaoAlbum")
        .TermosRelacionados("fotos expiradas", "fotos ausentes", "recuperar fotografias");

    private static void DocumentarMetodoRecuperarFotosAlbum(Documentacao d) => d
        .Descricao("Solicita a extracao das fotos ausentes a partir do video de uma publicacao do album.")
        .Objetivo("Repor somente imagens indisponiveis mantendo os vinculos, a ordem e as legendas do album.")
        .FuncionamentoERegras("AlbumId deve pertencer ao tenant e usuario atuais. PublicacaoAlbumId identifica a referencia ou zero escolhe a ultima elegivel. O mapa compacto foi capturado na geracao do video, nao nas configuracoes atuais do album. Usa o MP4 local; se expirou, envie o MP4 autorizado sem edicao por StarSessionUpload com entityType RecuperacaoFotosAlbum e entityId PublicacaoAlbum.Id, depois SendFile em partes sequenciais de ate 8 MB, no maximo 2 GB. VideoUploadToken e o uploadToken concluido dessa sessao, nao uma URL ou caminho. Aceito confirma agendamento, nao conclusao. Atualize a disponibilidade manualmente. Recuperacao simultanea no album e rejeitada. A extracao nao sobrescreve arquivos existentes; imagens recuperadas sao JPEG derivados do video e preservam compressao, cortes e efeitos. Nao baixa videos do YouTube nem promete qualidade original. Publicacoes sem mapa nao possuem recuperacao automatica.")
        .RelacionarEntidade("PublicacaoAlbum").RelacionarEntidade("AlbumFoto")
        .RelacionarOperacao("Memorias.Memorias.Fotos.ConsultarDisponibilidadeFotos")
        .TermosRelacionados("restaurar foto", "extrair frames", "recuperar album");
}
