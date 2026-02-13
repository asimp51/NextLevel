using GRC.WorkManagement.Dtos;
using System;
using System.Collections.Generic;

namespace GRC.MOC.Dtos
{
    public class GetManagementOfChangeForViewDto
    {
        public ManagementOfChangeDto ManagementOfChange { get; set; }

        public ProjectFileDto ProjectFile { get; set; }
        public int ProjectFileId { get; set; }
        public List<long?> ReviewerIds { get; set; }

        public DateTime CreationTime { get; set; }
        //
        // Summary:
        //     Creator user's id for this entity.
        public long? CreatorUserId { get; set; }
        public string UserName { get; set; }

        public string UserName2 { get; set; }
        public string UserName3 { get; set; }

        public string TypeOfChangeTitle { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string MOCCategoryTitle { get; set; }

        public string MOCSubCategoryTitle { get; set; }

        public int? WorkflowApprovalStatus { get; set; }

        public string FullName { get; set; }

    }
}