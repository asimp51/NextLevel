using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using GRC.Inspection.Dtos;
using Microsoft.AspNetCore.Http;


namespace GRC.InternalAudit
{
    public interface IAuditFindingsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAuditFindingForViewDto>> GetAll(GetAllAuditFindingsInput input);

        Task<GetAuditFindingForViewDto> GetAuditFindingForView(int id);

		Task<GetAuditFindingForEditOutput> GetAuditFindingForEdit(EntityDto input, int? planId, bool Isview);

        Task<object> CreateOrEdit(CreateOrEditAuditFindingDto input,string questionGuid = null);

		Task Delete(EntityDto input);
        Task<Tuple<Byte[], string>> DownloadDocument(string url);
        Task<string> UploadDocument(IFormFile files, string documentFolder);

        Task<bool> DeleteDocument(string Uri);
        Task<FileDto> GetAuditFindingsToExcel(GetAllAuditFindingsForExcelInput input);

        Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName);

        Task<List<AuditFindingChecklistQuestionLookupTableDto>> GetAllChecklistQuestionForTableDropdown();
		
		Task<List<AuditFindingOrganizationProcessLookupTableDto>> GetAllOrganizationProcessForTableDropdown();
		
		Task<List<AuditFindingOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
        Task<bool> IsJsonBasedChecklist(int? internalAuditChecklistId);
        Task<GetAuditFindingForEditOutput> GetJsonBasedFindingForEdit(string questionGuid, int? planId, int? internalAuditChecklistId);
    }
}