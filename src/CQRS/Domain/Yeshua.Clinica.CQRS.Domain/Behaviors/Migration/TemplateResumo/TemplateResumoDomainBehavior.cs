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
    public static partial class TemplateResumoDomainBehavior
    {
        public static DomainBehaviorResult Apply(ITemplateResumoEntity templateresumo, DomainOperationContext context)
        {
            PrepareCustom(templateresumo, context);

            var result = new DomainBehaviorResult();
            ValidateGenerated(templateresumo, context, result.Errors);
            ValidateCustom(templateresumo, context, result.Errors);

            if (result.IsValid)
            {
                CollectEventsCustom(templateresumo, context, result.Events);
            }

            return result;
        }

        private static void ValidateGenerated(ITemplateResumoEntity templateresumo, DomainOperationContext context, List<string> errors)
        {
            var isValid = context.Operation switch
            {
                DomainOperation.Registro => templateresumo.isValidInsert(),
                DomainOperation.Alteracao => templateresumo.isValidUpdate(),
                DomainOperation.Remocao => templateresumo.isValidDelete(),
                _ => true
            };

            if (!isValid)
            {
                errors.AddRange(templateresumo.getErroMensagens());
            }
        }

        static partial void PrepareCustom(ITemplateResumoEntity templateresumo, DomainOperationContext context);
        static partial void ValidateCustom(ITemplateResumoEntity templateresumo, DomainOperationContext context, List<string> errors);
        static partial void CollectEventsCustom(ITemplateResumoEntity templateresumo, DomainOperationContext context, List<IDomainEvent> events);
    }
}
//Dominio.Schemas.CQRS.SourceCodeDomainBehaviorMigration