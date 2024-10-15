using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.DocumentControl.Dtos;

namespace GRC.RiskManagement
{
    public interface IRiskAppetitesAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskAppetiteForViewDto>> GetAll(GetAllRiskAppetitesInput input);

        Task<GetRiskAppetiteForViewDto> GetRiskAppetiteForView(int Typeid, int AppetiteId);
        Task<GetRiskAppetiteForViewDto> GetRiskAppetite(int AppetiteId);
        Task<List<DocumentManagementOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
        Task<List<GetRiskAppetiteForViewDto>> GetStrategyHub(long oUId);
        Task<GetRiskAppetiteForViewDto> GetSingleStrategyHub(int TypeId);
        Task<GetRiskAppetiteForEditOutput> GetRiskAppetiteForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRiskAppetiteDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRiskAppetitesToExcel(GetAllRiskAppetitesForExcelInput input);

        Task<List<RiskAppetiteRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown();

    }
}