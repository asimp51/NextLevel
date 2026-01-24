using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.WorkManagement
{
    public interface IProjectFileWorkflowsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectFileWorkflowForViewDto>> GetAll(GetAllProjectFileWorkflowsInput input);

        Task<GetProjectFileWorkflowForViewDto> GetProjectFileWorkflowForView(int id);

		Task<GetProjectFileWorkflowForEditOutput> GetProjectFileWorkflowForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditProjectFileWorkflowDto input);
		object GetMyPendingApproval();


		Task<bool> Delete(EntityDto input);

		Task<FileDto> GetProjectFileWorkflowsToExcel(GetAllProjectFileWorkflowsForExcelInput input);

		
		Task<List<ProjectFileWorkflowUserLookupTableDto>> GetAllUserForTableDropdown();

		Task<List<ProjectFileWorkflowProjectFileLookupTableDto>> GetAllProjectFileForTableDropdown();

		/// <summary>
		/// Get workflow attachment for download (from Azure Blob Storage)
		/// </summary>
		Task<ProjectFileWorkflowDto> GetWorkflowAttachment(int workflowId);

    }
}