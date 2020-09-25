using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditSchedulesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditScheduleForViewDto>> GetAll(GetAllInternalAuditSchedulesInput input);

        Task<GetInternalAuditScheduleForViewDto> GetInternalAuditScheduleForView(int id);

		Task<GetInternalAuditScheduleForEditOutput> GetInternalAuditScheduleForEdit(EntityDto input);

        Task<object> CreateOrEdit(CreateOrEditInternalAuditScheduleDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditSchedulesToExcel(GetAllInternalAuditSchedulesForExcelInput input);

		
    }
}