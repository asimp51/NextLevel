using GRC.DocumentControl.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.DocumentManagements
{
    public class DocumentManagementsViewModel
    {
		public string FilterText { get; set; }

        public List<DocumentManagementDocumentTypeLookupTableDto> DocumentManagementDocumentTypeList { get; set; }

        public List<DocumentManagementDocumentCategoryLookupTableDto> DocumentManagementDocumentCategoryList { get; set; }

        public List<DocumentManagementOrganizationUnitLookupTableDto> DocumentManagementOrganizationUnitList { get; set; }

        public List<DocumentManagementUserLookupTableDto> DocumentManagementUserList { get; set; }
    }
}