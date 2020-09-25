using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditActivityAuditTeamsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditActivityAuditTeamForViewDto>> GetAll(GetAllInternalAuditActivityAuditTeamsInput input);

        Task<GetInternalAuditActivityAuditTeamForViewDto> GetInternalAuditActivityAuditTeamForView(int id);

		Task<GetInternalAuditActivityAuditTeamForEditOutput> GetInternalAuditActivityAuditTeamForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalAuditActivityAuditTeamDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditActivityAuditTeamsToExcel(GetAllInternalAuditActivityAuditTeamsForExcelInput input);

		
    }
}