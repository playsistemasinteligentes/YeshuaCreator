// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeEntityMigration
// </yeshua>


                using System;
                using Dominio.TiposPrimitivos;
                using System.Collections.Generic;
                using System.Linq;
                using System.Text;
                using System.Threading.Tasks;

                namespace Dominio.Entitys
                {
                    public partial class yDatacenterAccessEntity : IyDatacenterAccessEntity
{
    public string? Id { get; set; }
    public int CentralUserId { get; set; }
    public string Permission { get; set; }
    public string SubjectEmail { get; set; }
    public bool Enabled { get; set; }
    public DateTime GrantedAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string ChangedBy { get; set; }
    public bool? Deleted { get; set; }
    public DateTime? Changed { get; set; }
    public int? UserId { get; set; }
    public string OperationalEntityId { get; set; }
    private List<string> _erroMensagem = new List<string>();
 internal yDatacenterAccessEntity(string? id, int centraluserid, string permission, string subjectemail, bool enabled, DateTime grantedatutc, DateTime? revokedatutc, string changedby ){
 Id = id;
 CentralUserId = centraluserid;
 Permission = permission;
 SubjectEmail = subjectemail;
 Enabled = enabled;
 GrantedAtUtc = (grantedatutc < (new DateTime(1800, 1, 1))) ? DateTime.Now : grantedatutc;
 RevokedAtUtc = revokedatutc.HasValue && revokedatutc.Value < (new DateTime(1800, 1, 1)) ? DateTime.Now : revokedatutc;
 ChangedBy = changedby;
 Deleted = false;
 Changed = DateTime.Now;
 OperationalEntityId = Guid.NewGuid().ToString("N");
}
public bool isValidData()
{
_erroMensagem = new List<string>();
   if(string.IsNullOrEmpty(Permission))
   this._erroMensagem.Add("Permissao global deve ser informado.");
   if(string.IsNullOrEmpty(SubjectEmail))
   this._erroMensagem.Add("Email na concessao inicial deve ser informado.");
   if(GrantedAtUtc < (new DateTime(1800, 1, 1)))
   this._erroMensagem.Add("Concedido em UTC deve ser informado.");
   if(string.IsNullOrEmpty(ChangedBy))
   this._erroMensagem.Add("Origem da alteracao deve ser informado.");
return _erroMensagem.Count() <= 0;
}

                        public bool isValidInsert() => isValidData();
                        public bool isValidUpdate() => isValidData();
                        public bool isValidDelete() => true;
                        public List<string> getErroMensagens() => _erroMensagem;

                }
            }//Dominio.Schemas.CQRS.SourceCodeEntityMigration