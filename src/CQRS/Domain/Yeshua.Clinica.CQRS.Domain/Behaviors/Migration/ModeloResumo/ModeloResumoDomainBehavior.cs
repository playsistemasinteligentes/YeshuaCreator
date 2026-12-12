// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeDomainBehaviorMigration
// </yeshua>

using Dominio.Entitys;
using Dominio.Patterns.Domain;
using System.Collections.Generic;

namespace Dominio.Behaviors
{
    public static partial class ModeloResumoDomainBehavior
    {
        public static DomainBehaviorResult Apply(IModeloResumoEntity modeloresumo, DomainOperationContext context)
        {
            PrepareCustom(modeloresumo, context);

            var result = new DomainBehaviorResult();
            ValidateGenerated(modeloresumo, context, result.Errors);
            ValidateCustom(modeloresumo, context, result.Errors);

            if (result.IsValid)
            {
                CollectEventsCustom(modeloresumo, context, result.Events);
            }

            return result;
        }

        private static void ValidateGenerated(IModeloResumoEntity modeloresumo, DomainOperationContext context, List<string> errors)
        {
            var isValid = context.Operation switch
            {
                DomainOperation.Registro => modeloresumo.isValidInsert(),
                DomainOperation.Alteracao => modeloresumo.isValidUpdate(),
                DomainOperation.Remocao => modeloresumo.isValidDelete(),
                _ => true
            };

            if (!isValid)
            {
                errors.AddRange(modeloresumo.getErroMensagens());
            }
        }

        static partial void PrepareCustom(IModeloResumoEntity modeloresumo, DomainOperationContext context);
        static partial void ValidateCustom(IModeloResumoEntity modeloresumo, DomainOperationContext context, List<string> errors);
        static partial void CollectEventsCustom(IModeloResumoEntity modeloresumo, DomainOperationContext context, List<IDomainEvent> events);
    }
}
//Dominio.Schemas.CQRS.SourceCodeDomainBehaviorMigration