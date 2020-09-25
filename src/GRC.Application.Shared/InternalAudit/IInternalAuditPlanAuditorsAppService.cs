using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditPlanAuditorsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditPlanAuditorForViewDto>> GetAll(GetAllInternalAuditPlanAuditorsInput input);

        Task<GetInternalAuditPlanAuditorForViewDto> GetInternalAuditPlanAuditorForView(int id);

		Task<GetInternalAuditPlanAuditorForEditOutput> GetInternalAuditPlanAuditorForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalAuditPlanAuditorDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditPlanAuditorsToExcel(GetAllInternalAuditPlanAuditorsForExcelInput input);

		
    }
}