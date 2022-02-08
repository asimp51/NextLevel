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
        Task<dynamic> GetByAudit(int? planId);
        Task<dynamic> GetByClause(int? planId);
        Task<dynamic> GetByOrganizationProcess(int? planId);

        Task<dynamic> AuditByDepartmentChart();
        Task<dynamic> AuditChartYTD();
        Task<dynamic> AuditCount();
        Task<dynamic> AuditCountByStatus();

        Task<dynamic> ByAuditFindingClassification();
        Task<dynamic> ByAuditFindingClassificationChart();

        Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditSchedulesToExcel(GetAllInternalAuditSchedulesForExcelInput input);

		
    }
}