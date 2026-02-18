using GRC.MOC.Dtos;
using GRC.MRM.Dtos;
using GRC.WorkManagement.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.ManagementOfChanges
{
    public class MOCApprovalReportViewModel
    {
        public CreateOrEditManagementOfChangeDto ManagementOfChange { get; set; }
        public string TypeOfChangeTitle { get; set; }
        public string OrganizationUnitDisplayName { get; set; }
        public string UserName { get; set; }
        public string MOCCategoryTitle { get; set; }
        public string MOCSubCategoryTitle { get; set; }
        public int ProjectFileId { get; set; }
        public List<MOCFileDto> MOCFiles { get; set; }
        public List<ImpactItemDto> ImpactItems { get; set; }
        public List<CostItemDto> CostItems { get; set; }
        public List<TrainingItemDto> TrainingItems { get; set; }

        // Resolved display names for conditional fields
        public string ProcessNames { get; set; }
        public string DocumentName { get; set; }
        public int? DocumentFileId { get; set; }
        public string VendorName { get; set; }
        public string SoftwareName { get; set; }
        public string PersonnelUserName { get; set; }
        public string VerifiedByName { get; set; }

        // Current user workflow status
        public bool IsCurrentUserActiveApprover { get; set; }
        public bool HasCurrentUserAlreadyActed { get; set; }
        public bool IsWorkflowComplete { get; set; }
        public string WaitingForUserName { get; set; }
        public int CurrentUserWorkflowId { get; set; }

        // Implementation Responsibility
        public bool IsLastApprover { get; set; }
        public IEnumerable<Employee> ProjectFileUserList { get; set; }
    }
}
