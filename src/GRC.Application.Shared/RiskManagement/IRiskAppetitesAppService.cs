using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IRiskAppetitesAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskAppetiteForViewDto>> GetAll(GetAllRiskAppetitesInput input);

        Task<GetRiskAppetiteForViewDto> GetRiskAppetiteForView(int Typeid, int AppetiteId);
        Task<GetRiskAppetiteForViewDto> GetRiskAppetite(int AppetiteId);
        Task<List<GetRiskAppetiteForViewDto>> GetStrategyHub();
        Task<GetRiskAppetiteForViewDto> GetSingleStrategyHub(int TypeId);
        Task<GetRiskAppetiteForEditOutput> GetRiskAppetiteForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRiskAppetiteDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRiskAppetitesToExcel(GetAllRiskAppetitesForExcelInput input);

        Task<List<RiskAppetiteRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown();

    }
}