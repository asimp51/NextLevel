using GRC.DocumentControl.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.DocumentManagements
{
    public class CreateOrEditDocumentManagementViewModel
    {
       public CreateOrEditDocumentManagementDto DocumentManagement { get; set; }

	   		public string DisposalMethodDisposalMethodName { get; set;}

		public string DocumentTypeDocumentTypeName { get; set;}

		public string DocumentCategoryDocumentCategoryName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName { get; set;}
		public string LoginUserName { get; set; }


		public string UserName2 { get; set;}

		public List<long> MemberedReviewer { get; set; }


		public List<long> MemberedViewer { get; set; }

		public List<long> MemberedEditor { get; set; }

		public List<DocumentProcessDto> DocumentProcessList { get; set; }
		public List<DocumentActivityDto> DocumentActivityList { get; set; }

		public List<DocumentManagementDisposalMethodLookupTableDto> DocumentManagementDisposalMethodList { get; set;}

public List<DocumentManagementDocumentTypeLookupTableDto> DocumentManagementDocumentTypeList { get; set;}

public List<DocumentManagementDocumentCategoryLookupTableDto> DocumentManagementDocumentCategoryList { get; set;}

public List<DocumentManagementOrganizationUnitLookupTableDto> DocumentManagementOrganizationUnitList { get; set;}

public IEnumerable<SelectListItem> DocumentManagementUserList { get; set;}

		public List<DocumentManagementUserLookupTableDto> DocumentManagementControllerList { get; set; }

		public bool IsEditMode => DocumentManagement.Id.HasValue;
    }
}