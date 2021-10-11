using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.InternalAudit
{
    public interface IAuditFindingsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAuditFindingForViewDto>> GetAll(GetAllAuditFindingsInput input);

        Task<GetAuditFindingForViewDto> GetAuditFindingForView(int id);

		Task<GetAuditFindingForEditOutput> GetAuditFindingForEdit(EntityDto input,bool Isview);

		Task CreateOrEdit(CreateOrEditAuditFindingDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetAuditFindingsToExcel(GetAllAuditFindingsForExcelInput input);

		
		Task<List<AuditFindingChecklistQuestionLookupTableDto>> GetAllChecklistQuestionForTableDropdown();
		
		Task<List<AuditFindingOrganizationProcessLookupTableDto>> GetAllOrganizationProcessForTableDropdown();
		
		Task<List<AuditFindingOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
		
    }
}