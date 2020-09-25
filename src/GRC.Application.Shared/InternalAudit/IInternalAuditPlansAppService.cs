using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditPlansAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditPlanForViewDto>> GetAll(GetAllInternalAuditPlansInput input);

        Task<GetInternalAuditPlanForViewDto> GetInternalAuditPlanForView(int id);

		Task<GetInternalAuditPlanForEditOutput> GetInternalAuditPlanForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalAuditPlanDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditPlansToExcel(GetAllInternalAuditPlansForExcelInput input);

		
    }
}