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
    public static partial class yDatacenterAccessDomainBehavior
    {
        public static DomainBehaviorResult Apply(IyDatacenterAccessEntity ydatacenteraccess, DomainOperationContext context)
        {
            PrepareCustom(ydatacenteraccess, context);

            var result = new DomainBehaviorResult();
            ValidateGenerated(ydatacenteraccess, context, result.Errors);
            ValidateCustom(ydatacenteraccess, context, result.Errors);

            if (result.IsValid)
            {
                CollectEventsCustom(ydatacenteraccess, context, result.Events);
            }

            return result;
        }

        private static void ValidateGenerated(IyDatacenterAccessEntity ydatacenteraccess, DomainOperationContext context, List<string> errors)
        {
            var isValid = context.Operation switch
            {
                DomainOperation.Registro => ydatacenteraccess.isValidInsert(),
                DomainOperation.Alteracao => ydatacenteraccess.isValidUpdate(),
                DomainOperation.Remocao => ydatacenteraccess.isValidDelete(),
                _ => true
            };

            if (!isValid)
            {
                errors.AddRange(ydatacenteraccess.getErroMensagens());
            }
        }

        static partial void PrepareCustom(IyDatacenterAccessEntity ydatacenteraccess, DomainOperationContext context);
        static partial void ValidateCustom(IyDatacenterAccessEntity ydatacenteraccess, DomainOperationContext context, List<string> errors);
        static partial void CollectEventsCustom(IyDatacenterAccessEntity ydatacenteraccess, DomainOperationContext context, List<IDomainEvent> events);
    }
}
//Dominio.Schemas.CQRS.SourceCodeDomainBehaviorMigration