using GRC.InternalAudit.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.LookUps;
using GRC.InternalAudit;

namespace GRC.Web.Areas.App.Models.ChecklistMasters
{
    public class CreateOrEditChecklistMasterViewModel
    {
        public int ManagementSystemTypeId { get; set; }


         public List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess { get; set; }
        public CreateOrEditChecklistMasterDto ChecklistMaster { get; set; }
        public List<ChecklistMasterDto> ChecklistMasterList { get; set; }
        public List<ManagementSystemType> ManagementSystemType { get; set; }
        public List<ChecklistSubClause> ChecklistSubClause { get; set; }

        public List<ChecklistQuestion> ChecklistQuestion { get; set; }
        public List<OrganizationProcess> OrganizationProcess { get; set; }
        public List<int> SelectedOrganizationProcess { get; set; }

        public int? SelectedManagementSystemType { get; set; }

        public bool IsEditMode => ManagementSystemTypeId==0 ? false : true;
    }
}