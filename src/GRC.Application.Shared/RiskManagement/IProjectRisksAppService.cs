using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IProjectRisksAppService : IApplicationService
    {
        Task<PagedResultDto<GetProjectRiskForViewDto>> GetAll(GetAllProjectRisksInput input);

        Task<GetRiskHazardForEditOutput> GetProjectRiskForView(string activity);

        Task<GetProjectRiskForEditOutput> GetProjectRiskForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditProjectRiskDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetProjectRisksToExcel(GetAllProjectRisksForExcelInput input);

        Task<List<ProjectRiskProjectSubTypeLookupTableDto>> GetAllProjectSubTypeForTableDropdown();

    }
}