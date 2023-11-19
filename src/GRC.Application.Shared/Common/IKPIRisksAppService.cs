using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Common.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.Common
{
    public interface IKPIRisksAppService : IApplicationService
    {
        Task<PagedResultDto<GetKPIRiskForViewDto>> GetAll(GetAllKPIRisksInput input);

        Task<GetKPIRiskForViewDto> GetKPIRiskForView(int id);

        Task<GetKPIRiskForEditOutput> GetKPIRiskForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditKPIRiskDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetKPIRisksToExcel(GetAllKPIRisksForExcelInput input);

        Task<List<KPIRiskKPILookupTableDto>> GetAllKPIForTableDropdown();

        Task<List<KPIRiskRiskLookupTableDto>> GetAllRiskForTableDropdown();

    }
}