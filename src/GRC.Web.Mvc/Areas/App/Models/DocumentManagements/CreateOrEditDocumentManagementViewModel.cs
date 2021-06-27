using GRC.DocumentControl.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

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

		public string UserName2 { get; set;}


       public List<DocumentManagementDisposalMethodLookupTableDto> DocumentManagementDisposalMethodList { get; set;}

public List<DocumentManagementDocumentTypeLookupTableDto> DocumentManagementDocumentTypeList { get; set;}

public List<DocumentManagementDocumentCategoryLookupTableDto> DocumentManagementDocumentCategoryList { get; set;}

public List<DocumentManagementOrganizationUnitLookupTableDto> DocumentManagementOrganizationUnitList { get; set;}

public List<DocumentManagementUserLookupTableDto> DocumentManagementUserList { get; set;}


	   public bool IsEditMode => DocumentManagement.Id.HasValue;
    }
}