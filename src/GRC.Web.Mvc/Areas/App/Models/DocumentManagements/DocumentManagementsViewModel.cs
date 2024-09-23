using GRC.DocumentControl.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.DocumentManagements
{
    public class DocumentManagementsViewModel
    {
		public string FilterText { get; set; }

        public List<DocumentManagementDocumentTypeLookupTableDto> DocumentManagementDocumentTypeList { get; set; }

        public List<DocumentManagementDocumentCategoryLookupTableDto> DocumentManagementDocumentCategoryList { get; set; }

        public IEnumerable<SelectListItem> DocumentManagementOrganizationUnitList { get; set; }

        public List<DocumentManagementUserLookupTableDto> DocumentManagementUserList { get; set; }
    }
}