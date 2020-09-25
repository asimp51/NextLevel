using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditScheduleAuditCriteriasesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditScheduleAuditCriteriasForViewDto>> GetAll(GetAllInternalAuditScheduleAuditCriteriasesInput input);

        Task<GetInternalAuditScheduleAuditCriteriasForViewDto> GetInternalAuditScheduleAuditCriteriasForView(int id);

		Task<GetInternalAuditScheduleAuditCriteriasForEditOutput> GetInternalAuditScheduleAuditCriteriasForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalAuditScheduleAuditCriteriasDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditScheduleAuditCriteriasesToExcel(GetAllInternalAuditScheduleAuditCriteriasesForExcelInput input);

		
    }
}