using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.KPIManagement
{
    public interface IKPIReportTemplatesAppService : IApplicationService
    {
        Task<PagedResultDto<GetKPIReportTemplateForViewDto>> GetAll(GetAllKPIReportTemplatesInput input);

        Task<GetKPIReportTemplateForEditOutput> GetKPIReportTemplateForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditKPIReportTemplateDto input);

        Task Delete(EntityDto input);

        Task<List<KPIReportTemplateUserLookupTableDto>> GetAllUserForTableDropdown();

    }
}