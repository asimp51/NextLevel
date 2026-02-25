using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inpection.Dtos;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.Inpection
{
    public interface IInspectionsAppService : IApplicationService
    {
        Task<PagedResultDto<GetInspectionForViewDto>> GetAll(GetAllInspectionsInput input);

        Task<GetInspectionForEditOutput> GetInspectionForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditInspectionDto input);

        Task Delete(EntityDto input);

        Task<List<InspectionOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

        Task<List<InspectionTypeLookupTableDto>> GetAllInspectionTypeForTableDropdown();

        Task<List<InspectionLocationLookupTableDto>> GetAllInspectionLocationForTableDropdown();

        Task<IEnumerable<Employee>> UserListWithDepartment();

        Task<List<IncidentUserLookupTableDto1>> GetAllUserForTableDropdown();

        Task<List<VendorLookupDto>> GetAllVendorsForDropdown();

        Task<VendorLookupDto> GetVendorById(int vendorId);

        Task AttachChecklist(int inspectionId, int checklistId);

        Task<GetInspectionForViewDto> GetInspectionWithChecklist(int inspectionId);

        Task UpdateInspectionJsonData(UpdateInspectionJsonDataInput input);

        #region Non-Conformity Management

        /// <summary>
        /// Updates question finding and creates NC if Non-Compliant
        /// </summary>
        Task<NonConformityDto> UpdateQuestionFinding(UpdateQuestionFindingInput input);

        /// <summary>
        /// Sends NC to external vendor for communication
        /// </summary>
        Task SendToExternal(SendToExternalInput input);

        /// <summary>
        /// Sends question to external vendors with separate access token per vendor
        /// </summary>
        Task SendToExternalForQuestion(SendToExternalForQuestionInput input);

        /// <summary>
        /// Gets external accesses for a question (for vendor tabs on internal side)
        /// </summary>
        Task<List<QuestionExternalAccessDto>> GetQuestionExternalAccesses(int inspectionId, string questionId);

        /// <summary>
        /// Gets communications for a question filtered by vendor (for per-vendor thread)
        /// </summary>
        Task<List<CommunicationDto>> GetQuestionCommunicationsForVendor(int inspectionId, string questionId, int vendorId);

        /// <summary>
        /// Sends NC to internal user for response
        /// </summary>
        Task SendToInternal(SendToInternalInput input);

        /// <summary>
        /// Changes NC status (Open, InProgress, Closed)
        /// </summary>
        Task ChangeNcStatus(ChangeNcStatusInput input);

        /// <summary>
        /// Closes a Non-Conformity
        /// </summary>
        Task CloseNc(CloseNcInput input);

        /// <summary>
        /// Updates NC title and description
        /// </summary>
        Task UpdateNonConformity(UpdateNonConformityInput input);

        /// <summary>
        /// Gets list of Non-Conformities for an inspection
        /// </summary>
        Task<List<NonConformityListItemDto>> GetNonConformitiesList(int inspectionId);

        #endregion

        #region Communication

        /// <summary>
        /// Adds a communication message to NC thread
        /// </summary>
        Task<CommunicationDto> AddCommunication(AddCommunicationInput input);

        /// <summary>
        /// Gets all communications for an inspection (grouped by NC)
        /// </summary>
        Task<List<CommunicationListDto>> GetAllCommunications(int inspectionId);

        /// <summary>
        /// Gets communications for a specific NC
        /// </summary>
        Task<List<CommunicationDto>> GetNcCommunications(int inspectionId, string ncId);

        /// <summary>
        /// Gets communications stored on a question (visual checklist flow)
        /// </summary>
        Task<List<CommunicationDto>> GetQuestionCommunications(int inspectionId, string questionId);

        /// <summary>
        /// Deletes a communication message (soft delete - only sender can delete)
        /// </summary>
        Task DeleteCommunication(DeleteCommunicationInput input);

        #endregion

        #region Evidence/Files

        /// <summary>
        /// Uploads evidence file to Azure Blob
        /// </summary>
        Task<FileEvidenceDto> UploadEvidence(UploadEvidenceInput input);

        /// <summary>
        /// Accepts or rejects an evidence file
        /// </summary>
        Task ReviewEvidence(ReviewEvidenceInput input);

        /// <summary>
        /// Gets all files for an inspection with status
        /// </summary>
        Task<FileEvidenceListDto> GetAllFiles(int inspectionId);

        /// <summary>
        /// Gets files for a specific NC
        /// </summary>
        Task<List<FileEvidenceDto>> GetNcFiles(int inspectionId, string ncId);

        /// <summary>
        /// Deletes an evidence file
        /// </summary>
        Task DeleteEvidence(int inspectionId, string ncId, string fileId);

        /// <summary>
        /// Uploads a communication attachment file
        /// </summary>
        Task<FileEvidenceDto> UploadCommunicationAttachment(UploadEvidenceInput input);

        #endregion

        #region Root Cause

        /// <summary>
        /// Submits root cause analysis
        /// </summary>
        Task SubmitRootCause(SubmitRootCauseInput input);

        /// <summary>
        /// Approves or rejects root cause analysis
        /// </summary>
        Task ReviewRootCause(ReviewRootCauseInput input);

        /// <summary>
        /// Gets root cause for a specific NC
        /// </summary>
        Task<RootCauseDto> GetRootCause(int inspectionId, string ncId);

        #endregion

        #region Dashboard & Reports

        /// <summary>
        /// Gets inspection dashboard data for expanded row
        /// </summary>
        Task<InspectionDashboardDto> GetInspectionDashboard(int inspectionId);

        /// <summary>
        /// Gets audit trail for inspection
        /// </summary>
        Task<AuditTrailListDto> GetAuditTrail(int inspectionId, string ncId = null);

        #endregion

        #region External Access

        /// <summary>
        /// Validates external access token and returns NC data
        /// </summary>
        Task<ExternalAccessOutput> ValidateExternalAccess(string accessToken);

        /// <summary>
        /// Records external user access (for audit trail)
        /// </summary>
        Task RecordExternalAccess(string accessToken, string ipAddress, string userAgent);

        #endregion

        #region Inspection Files (General)

        /// <summary>
        /// Uploads a general file to inspection (stored in Azure Blob)
        /// </summary>
        Task<InspectionFileDto> UploadInspectionFile(UploadInspectionFileInput input);

        /// <summary>
        /// Gets all general files for an inspection from Azure Blob
        /// </summary>
        Task<List<InspectionFileDto>> GetInspectionFiles(int inspectionId);

        /// <summary>
        /// Deletes a general file from inspection (removes from Azure Blob)
        /// </summary>
        Task DeleteInspectionFile(DeleteInspectionFileInput input);

        #endregion

        #region Checklist Question Pagination (Audit-style)

        /// <summary>
        /// Gets a single checklist question for edit with pagination info
        /// </summary>
        Task<GetChecklistQuestionForEditOutput> GetChecklistQuestionForEdit(GetChecklistQuestionInput input);

        /// <summary>
        /// Saves checklist answer (auto-save on navigation/selection)
        /// Auto-creates NC when FindingId=2 and ReportFinding=true
        /// </summary>
        Task<SaveChecklistAnswerOutput> SaveChecklistAnswer(SaveChecklistAnswerInput input);

        /// <summary>
        /// Gets answered pages grouped by finding status for color-coded pagination (all questions)
        /// </summary>
        Task<AnsweredPagesStatusDto> GetAnsweredPagesByFindingStatus(int inspectionId);

        /// <summary>
        /// Gets answered pages grouped by finding status for color-coded pagination (specific subtitle)
        /// </summary>
        Task<AnsweredPagesStatusDto> GetAnsweredPagesByFindingStatusForSubtitle(GetChecklistQuestionInput input);

        /// <summary>
        /// Gets completion status for inspection (total, answered, unanswered)
        /// </summary>
        Task<InspectionCompletionStatusDto> GetCompletionStatus(int inspectionId);

        /// <summary>
        /// Completes the inspection and updates status
        /// </summary>
        Task<CompleteInspectionOutput> CompleteInspection(CompleteInspectionInput input);

        #endregion

        #region Response Image Upload

        /// <summary>
        /// Uploads a response image (photo, media, annotation, signature) to Azure Blob storage.
        /// Returns the blob URL to replace base64 data in the checklist JSON.
        /// </summary>
        Task<string> UploadResponseImage(string base64Data, int inspectionId, int checklistId, string questionId, string imageType);

        #endregion

        #region Report Settings

        /// <summary>
        /// Saves report settings for an inspection
        /// </summary>
        Task SaveReportSettings(SaveReportSettingsInput input);

        /// <summary>
        /// Gets report settings for an inspection (falls back to checklist defaults if not set)
        /// </summary>
        Task<ReportSettingsDto> GetReportSettings(int inspectionId);

        #endregion

    }
}