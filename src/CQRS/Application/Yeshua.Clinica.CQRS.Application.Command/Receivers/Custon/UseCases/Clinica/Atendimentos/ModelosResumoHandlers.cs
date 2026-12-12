using Aplication.Interfaces.Services;
using Clinica.Atendimentos;
using Clinica.Modelos;
using Command.UseCase;
using Dominio.Interfaces;
using IRepository.Read;
using IRepository.Write;
using RepositoryInterfaces.Patterns.Command;
using RepositoryInterfaces.Patterns.UnitOfWork;

namespace Command.Receivers.UseCase;

internal static class ModeloResumoMapping
{
    public static ModeloResumoInfo ToInfo(ModeloResumo model) => new() {
        Id = model.Id, Nome = model.Nome, OrientacaoGeral = model.OrientacaoGeral,
        Sistema = model.Sistema, Ativo = model.Ativo, Padrao = model.Padrao,
        Campos = model.Campos.Select(f => new CampoResumoModeloInfo { Chave = f.Chave, Instrucao = f.Instrucao }).ToList()
    };
}

