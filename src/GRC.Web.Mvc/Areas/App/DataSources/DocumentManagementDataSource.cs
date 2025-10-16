using DevExpress.DataAccess.ObjectBinding;
using GRC.Authorization.Users.Dto;
using GRC.DocumentControl.Dtos;
using GRC.MOC.Dtos;
using System.Collections.Generic;
using System.ComponentModel;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("DocumentManagement")]
    [HighlightedClass]
    public class DocumentManagementDataSource
    {
        public DocumentManagementDto DocumentManagement { get; set; }
        public ManagementOfChangeDto ManagementOfChange { get; set; }


        public string DisposalMethodDisposalMethodName { get; set; }

        public string DocumentTypeDocumentTypeName { get; set; }

        public string DocumentCategoryDocumentCategoryName { get; set; }
        public string DocumentReviewersName { get; set; }
        public string DocumentCirclesName { get; set; }

        public string DocumentViewerName { get; set; }
        public string DocumentChangerName { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        public List<long?> ReviewerIds { get; set; }
        public List<long?> CircleIds { get; set; }

        public int? FilId { get; set; }
        public string UserName { get; set; }

        public List<UserListDto> Reviewers { get; set; }

        public string UserName2 { get; set; }
        public string UserName3 { get; set; }
    }
}
