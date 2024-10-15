using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.WorkManagement.Dtos;
using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;

namespace GRC.DocumentControl
{
    public interface IDocumentManagementsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentManagementForViewDto>> GetAll(GetAllDocumentManagementsInput input);

        Task<GetDocumentManagementForViewDto> GetDocumentManagementForView(int id);
        Task<List<GetProjectForViewDto>> GetProjectChilds(int id, int action, int? direction);
        Task<List<UserListDto>> GetProjectUsers(int id);
        Task<GetProjectForEditOutput> GetProjectForEdit(EntityDto input);
        Task<IEnumerable<SelectListItem>> UserListWithDepartment(int? Id, int? type);

        Task<GetDocumentManagementForEditOutput> GetDocumentManagementForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditDocumentManagementDto input);
		Task UpdateApprover(CreateOrEditDocumentManagementDto input);
	//	Task<IEnumerable<SelectListItem>> UserListWithDepartment();
        Task<IEnumerable<Employee>> UserListWithDepartment();
		Task<List<FileData>> GetOrganizationFolders();

        Task<int> GetProjectId(int? Id);
		Task<List<int>> GetProjectsWithIds(List<long> Ids);
        Task<string> UploadDocument(IFormFile files, string documentFolder);

        Task Delete(EntityDto input);

		Task<FileDto> GetDocumentManagementsToExcel(GetAllDocumentManagementsForExcelInput input);

		
		Task<List<DocumentManagementDisposalMethodLookupTableDto>> GetAllDisposalMethodForTableDropdown();
		
		Task<List<DocumentManagementDocumentTypeLookupTableDto>> GetAllDocumentTypeForTableDropdown();
		
		Task<List<DocumentManagementDocumentCategoryLookupTableDto>> GetAllDocumentCategoryForTableDropdown();
		
		Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();
		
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