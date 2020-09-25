using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InternalAuditPlanAuditTeams
{
    public class CreateOrEditInternalAuditPlanAuditTeamViewModel
    {
       public CreateOrEditInternalAuditPlanAuditTeamDto InternalAuditPlanAuditTeam { get; set; }

	   
       
	   public bool IsEditMode => InternalAuditPlanAuditTeam.Id.HasValue;
    }
}