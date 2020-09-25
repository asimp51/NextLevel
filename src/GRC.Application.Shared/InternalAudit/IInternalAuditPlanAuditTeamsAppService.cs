using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditPlanAuditTeamsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditPlanAuditTeamForViewDto>> GetAll(GetAllInternalAuditPlanAuditTeamsInput input);

        Task<GetInternalAuditPlanAuditTeamForViewDto> GetInternalAuditPlanAuditTeamForView(int id);

		Task<GetInternalAuditPlanAuditTeamForEditOutput> GetInternalAuditPlanAuditTeamForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalAuditPlanAuditTeamDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditPlanAuditTeamsToExcel(GetAllInternalAuditPlanAuditTeamsForExcelInput input);

		
    }
}