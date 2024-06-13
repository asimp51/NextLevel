using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IRiskPostMitigationsAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskPostMitigationForViewDto>> GetAll(GetAllRiskPostMitigationsInput input);

        Task<GetRiskPostMitigationForViewDto> GetRiskPostMitigationForView(int id);

        Task<GetRiskPostMitigationForEditOutput> GetRiskPostMitigationForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRiskPostMitigationDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRiskPostMitigationsToExcel(GetAllRiskPostMitigationsForExcelInput input);

        Task<List<RiskPostMitigationRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown();

    }
}