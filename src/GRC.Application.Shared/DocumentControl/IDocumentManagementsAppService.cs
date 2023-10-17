using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.DocumentControl
{
    public interface IDocumentManagementsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentManagementForViewDto>> GetAll(GetAllDocumentManagementsInput input);

        Task<GetDocumentManagementForViewDto> GetDocumentManagementForView(int id);

		Task<GetDocumentManagementForEditOutput> GetDocumentManagementForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditDocumentManagementDto input);
		Task UpdateApprover(CreateOrEditDocumentManagementDto input);
		Task<IEnumerable<SelectListItem>> UserListWithDepartment();
		Task<int> GetProjectId(int? Id);


		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentManagementsToExcel(GetAllDocumentManagementsForExcelInput input);

		
		Task<List<DocumentManagementDisposalMethodLookupTableDto>> GetAllDisposalMethodForTableDropdown();
		
		Task<List<DocumentManagementDocumentTypeLookupTableDto>> GetAllDocumentTypeForTableDropdown();
		
		Task<List<DocumentManagementDocumentCategoryLookupTableDto>> GetAllDocumentCategoryForTableDropdown();
		
		Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
		Task<List<DocumentManagementUserLookupTableDto>> GetAllUserForTableDropdown();
		Task<List<DocumentManagementUserLookupTableDto>> GetAllUserForDM(int Id);
		Task<List<DocumentManagementUserLookupTableDto>> GetSelectedUserForDM(int Id);

		

		Task<List<DocumentManagementUserLookupTableDto>> GetAllDocumentControllerForTableDropdown();

		
		Task<dynamic> DMCategoryByDepartmentChart();

		Task<dynamic> DMTypeByDepartmentChart();

		Task<dynamic> ByDocTypeCount();

		Task<dynamic> ByDocCategoryCount();

		Task<dynamic> DocImplementationProgress();

	}
}