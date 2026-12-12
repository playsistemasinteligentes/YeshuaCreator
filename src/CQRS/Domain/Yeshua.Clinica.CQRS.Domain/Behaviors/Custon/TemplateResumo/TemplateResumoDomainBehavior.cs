using Clinica.Modelos;
using Dominio.Entitys;
using Dominio.Patterns.Domain;
using System.Text.Json;

namespace Dominio.Behaviors;

public static partial class TemplateResumoDomainBehavior
{
    static partial void ValidateCustom(ITemplateResumoEntity entity, DomainOperationContext context, List<string> errors)
    {
        if(context.Operation is not (DomainOperation.Registro or DomainOperation.Alteracao)) return;
        try {
            var definition=JsonSerializer.Deserialize(entity.ConfiguracaoJson,ModelosResumoJson.Default.DefinicaoResumo)
                ?? throw new ArgumentException("Informe as instruções e os campos do template.");
            ModelosResumo.Validar(new(entity.Id.GetValueOrDefault(),entity.Nome,definition.OrientacaoGeral,definition.Campos,false,entity.Ativo));
        } catch(Exception e) when(e is JsonException or ArgumentException) { errors.Add("Configuração do template inválida: "+e.Message); }
    }
}
