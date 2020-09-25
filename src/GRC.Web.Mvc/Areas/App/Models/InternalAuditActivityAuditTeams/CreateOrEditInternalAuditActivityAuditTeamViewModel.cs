using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditActivityAuditTeams
{
    public class CreateOrEditInternalAuditActivityAuditTeamViewModel
    {
       public CreateOrEditInternalAuditActivityAuditTeamDto InternalAuditActivityAuditTeam { get; set; }

	   
       
	   public bool IsEditMode => InternalAuditActivityAuditTeam.Id.HasValue;
    }
}