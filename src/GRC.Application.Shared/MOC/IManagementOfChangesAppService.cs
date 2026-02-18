using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MOC.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.WorkManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.MOC
{
    public interface IManagementOfChangesAppService : IApplicationService
    {
        Task<PagedResultDto<GetManagementOfChangeForViewDto>> GetAll(GetAllManagementOfChangesInput input);
        Task<List<ManagementOfChangeUserLookupTableDto>> GetAllDocumentManagementForTableDropdown();
        Task<IEnumerable<Employee>> UserListWithDepartment();
        Task<List<ProjectFileWorkflowDto>> GetSelectedUser(int? id);

        Task<GetManagementOfChangeForViewDto> GetManagementOfChangeForView(int id);

        Task<GetManagementOfChangeForEditOutput> GetManagementOfChangeForEdit(EntityDto input);

        Task<int> CreateOrEdit(CreateOrEditManagementOfChangeDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetManagementOfChangesToExcel(GetAllManagementOfChangesForExcelInput input);

        Task<List<ManagementOfChangeUserLookupTableDto>> GetAllUserForTableDropdown();
        Task<List<RiskIdentificationDto>> GetAllRiskIdentification(int id);
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllTypeOfChangeForTableDropdown();
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllRiskCategoryForTableDropdown();
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllMOCCategoryForTableDropdown();
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllMOCSubCategoryForTableDropdown();
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetMOCSubCategoryByMOCCategoryId(int mocCategoryId);
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllBIProcessForTableDropdown();
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetBIProcessByOrganizationUnitId(long organizationUnitId);
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetProcessesByDepartments(long[] departmentIds);

        Task<List<ManagementOfChangeOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllVendorForTableDropdown();
        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllSoftwareForTableDropdown();

        // Send for Approval Workflow
        Task SendForApproval(SendMOCForApprovalInput input);
        Task<WorkflowDefinitionDto> GetMOCWorkflowDefinition(int mocId);

        Task UpdateImplementeeSignature(int mocId, string implementeeSignature);
        Task<List<ActivityHistoryDto>> GetMOCActivityHistory(int mocId);

        // Analytics Methods
        Task<IEnumerable<dynamic>> MOCCountByStatus();
        Task<IEnumerable<dynamic>> MOCCountByDepartment();
        Task<IEnumerable<dynamic>> MOCCountByPriority();
        Task<IEnumerable<dynamic>> MOCCountByTypeOfChange();
        Task<IEnumerable<dynamic>> MOCTrendByMonth();

        // Document Vault Methods
        Task<List<MOCFileDto>> GetMOCFiles(int mocId);
        Task<string> UploadMOCDocument(int mocId, System.IO.Stream fileStream, string fileName, string directoryName);
        Task<bool> DeleteMOCDocument(string fileUrl);
        Task<(byte[], string)> DownloadDocument(string url);

        // Get approved and current documents for Document Change type
        Task<List<ManagementOfChangeUserLookupTableDto>> GetApprovedAndCurrentDocuments();

        // Task Management Methods
        Task<List<TodolistDto>> GetMOCTasks(int mocId);
        Task<bool> HasOpenTasks(int mocId);
        Task ValidateMOCCanBeClosed(int mocId);

        // Find existing MOC by document RecordId
        Task<int?> GetMOCIdByDocumentRecordId(int recordId);
    }
}