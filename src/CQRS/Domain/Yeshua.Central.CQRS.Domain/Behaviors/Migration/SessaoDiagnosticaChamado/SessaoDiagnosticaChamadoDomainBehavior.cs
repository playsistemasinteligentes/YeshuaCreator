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
    public static partial class SessaoDiagnosticaChamadoDomainBehavior
    {
        public static DomainBehaviorResult Apply(ISessaoDiagnosticaChamadoEntity sessaodiagnosticachamado, DomainOperationContext context)
        {
            PrepareCustom(sessaodiagnosticachamado, context);

            var result = new DomainBehaviorResult();
            ValidateGenerated(sessaodiagnosticachamado, context, result.Errors);
            ValidateCustom(sessaodiagnosticachamado, context, result.Errors);

            if (result.IsValid)
            {
                CollectEventsCustom(sessaodiagnosticachamado, context, result.Events);
            }

            return result;
        }

        private static void ValidateGenerated(ISessaoDiagnosticaChamadoEntity sessaodiagnosticachamado, DomainOperationContext context, List<string> errors)
        {
            var isValid = context.Operation switch
            {
                DomainOperation.Registro => sessaodiagnosticachamado.isValidInsert(),
                DomainOperation.Alteracao => sessaodiagnosticachamado.isValidUpdate(),
                DomainOperation.Remocao => sessaodiagnosticachamado.isValidDelete(),
                _ => true
            };

            if (!isValid)
            {
                errors.AddRange(sessaodiagnosticachamado.getErroMensagens());
            }
        }

        static partial void PrepareCustom(ISessaoDiagnosticaChamadoEntity sessaodiagnosticachamado, DomainOperationContext context);
        static partial void ValidateCustom(ISessaoDiagnosticaChamadoEntity sessaodiagnosticachamado, DomainOperationContext context, List<string> errors);
        static partial void CollectEventsCustom(ISessaoDiagnosticaChamadoEntity sessaodiagnosticachamado, DomainOperationContext context, List<IDomainEvent> events);
    }
}
//Dominio.Schemas.CQRS.SourceCodeDomainBehaviorMigration