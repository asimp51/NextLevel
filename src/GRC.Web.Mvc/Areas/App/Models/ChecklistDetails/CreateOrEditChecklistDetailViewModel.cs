using GRC.QMS.App.InternalAudit.Dtos;

using GRC.InternalAudit.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.LookUps;
using GRC.InternalAudit;
namespace GRC.Web.Areas.App.Models.ChecklistDetails
{
    public class CreateOrEditChecklistDetailViewModel
    {
       public CreateOrEditChecklistDetailDto ChecklistDetail { get; set; }

        public List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess { get; set; }
        public List<ChecklistMasterDto> ChecklistMasterList { get; set; }
        public List<ManagementSystemType> ManagementSystemType { get; set; }
        public List<ChecklistSubClauseDto> ChecklistSubClause { get; set; }

        public List<ChecklistQuestionDto> ChecklistQuestion { get; set; }
        public ChecklistQuestionDto ChecklistQuestionSingle { get; set; }
        public OrganizationProcessDto OrganizationProcesses { get; set; }

        public List<OrganizationProcessDto> OrganizationProcess { get; set; }
        public List<int> SelectedOrganizationProcess { get; set; }

        public int? SelectedManagementSystemType { get; set; }

        public int InternalAuditChecklistId { get; set; }
        public int? InternalAuditPlanId { get; set; }
        public int? AuditScheduleId { get; set; }
        public int? ChecklistType { get; set; }

        // Audit Schedule Info
        public string AuditCode { get; set; }

        public bool IsEditMode => ChecklistDetail.Id.HasValue;
    }
}