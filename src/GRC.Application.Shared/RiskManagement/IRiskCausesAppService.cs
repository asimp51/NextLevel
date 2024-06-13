using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IRiskCausesAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskCauseForViewDto>> GetAll(GetAllRiskCausesInput input);

        Task<GetRiskCauseForViewDto> GetRiskCauseForView(int id);

        Task<GetRiskCauseForEditOutput> GetRiskCauseForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRiskCauseDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRiskCausesToExcel(GetAllRiskCausesForExcelInput input);

        Task<List<RiskCauseRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown();

    }
}