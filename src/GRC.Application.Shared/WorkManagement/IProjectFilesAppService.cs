using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.MOC.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using GRC.Wopi.Dtos;

namespace GRC.WorkManagement
{
    public interface IProjectFilesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetProjectFileForViewDto>> GetAll(GetAllProjectFilesInput input);
		Task<PagedResultDto<GetProjectFileForViewDto>> MyApproval(GetAllProjectFilesInput input);
		Task<PagedResultDto<GetProjectFileForViewDto>> MyApprovalHistory(GetAllProjectFilesInput input);
		Task<PagedResultDto<GetManagementOfChangeForViewDto>> MyMOCApproval(GetAllManagementOfChangesInput input);
		Task<string> GetUri();
		Task<ProjectFileDto> LoadFileQuiz(int Id);
		Task SaveFileQuiz(int Id, string quiz);
        Task<GetProjectFileForViewDto> CurrentFile(int id);

        Task<GetProjectFileForViewDto> GetProjectFileForView(int id);
		Task<List<ProjectFileWorkflowDto>> GetSelectedUser(int? id);

		Task<GetProjectFileForEditOutput> GetProjectFileForEdit(EntityDto input);
		Task<IEnumerable<Employee>> UserListWithDepartment();
		
		int GetProjectFileWorkflowId(int Id);
        Task<bool> DeleteWorkflow(EntityDto input);

        Task CreateOrEdit(CreateOrEditProjectFileDto input);

        Task Create(CreateProjectFileDto input);
		Task<int> Update(EditProjectFileDto input);
		Task<object> RetentoinUpdate(RetentionProjectFileDto input);
		Task Review(EntityDto input);

        Task Delete(EntityDto input);

		//Task<FileDto> GetProjectFilesToExcel(GetAllProjectFilesForExcelInput input);

		
		Task<List<ProjectFileProjectLookupTableDto>> GetAllProjectForTableDropdown(int id);

		// Custom Workflow Methods
		Task CreateCustomWorkflow(CreateCustomWorkflowInput input);
		Task<WorkflowDefinitionDto> GetWorkflowDefinition(int projectFileId);
		Task<bool> CanEditWorkflow(int projectFileId);

		// ViewProjectFileModal Methods
		Task UpdateViewModalData(UpdateViewModalDataInput input);

		// Activity History
		Task<List<ActivityHistoryDto>> GetProjectFileActivityHistory(int projectFileId);

		// Workflow Summary PDF
		/// <summary>
		/// Generate workflow summary PDF
		/// PdfType: 1 = Summary Only, 2 = Document with Summary
		/// </summary>
		Task<WorkflowSummaryPdfOutput> GenerateWorkflowSummaryPdf(GenerateWorkflowPdfInput input);

		// Resubmit Rejected Document
		/// <summary>
		/// Get rejected document data for resubmission
		/// Returns pre-populated data for creating a new version
		/// </summary>
		Task<GetProjectFileForEditOutput> GetRejectedDocumentForResubmit(int rejectedDocumentId);

		#region ONLYOFFICE / WOPI Integration

		/// <summary>
		/// Get file information for WOPI CheckFileInfo endpoint
		/// </summary>
		Task<WopiFileInfoDto> GetWopiFileInfoAsync(int fileId);

		/// <summary>
		/// Get file content bytes for WOPI GetFile endpoint
		/// </summary>
		Task<byte[]> GetWopiFileContentAsync(int fileId);

		/// <summary>
		/// Update file content for WOPI PutFile endpoint
		/// </summary>
		Task UpdateWopiFileContentAsync(int fileId, byte[] content);

		/// <summary>
		/// Handle ONLYOFFICE callback when document is saved
		/// </summary>
		Task<OnlyOfficeCallbackResponseDto> HandleOnlyOfficeCallbackAsync(int fileId, OnlyOfficeCallbackDto callback);

		/// <summary>
		/// Get editor configuration for ONLYOFFICE Document Server
		/// </summary>
		Task<OnlyOfficeEditorConfigDto> GetOnlyOfficeEditorConfigAsync(int fileId);

		/// <summary>
		/// Generate a unique document key for ONLYOFFICE
		/// </summary>
		Task<string> GenerateDocumentKeyAsync(int fileId);

		#endregion

    }
}