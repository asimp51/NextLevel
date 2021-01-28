using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.QMS.App.InternalAudit
{
    public interface IInternalAuditPlanChecklistsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditPlanChecklistForViewDto>> GetAll(GetAllInternalAuditPlanChecklistsInput input);

        Task<GetInternalAuditPlanChecklistForViewDto> GetInternalAuditPlanChecklistForView(int id);

		Task<GetInternalAuditPlanChecklistForEditOutput> GetInternalAuditPlanChecklistForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalAuditPlanChecklistDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditPlanChecklistsToExcel(GetAllInternalAuditPlanChecklistsForExcelInput input);

		
    }
}