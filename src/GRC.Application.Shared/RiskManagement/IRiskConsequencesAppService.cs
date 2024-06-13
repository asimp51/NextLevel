using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IRiskConsequencesAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskConsequenceForViewDto>> GetAll(GetAllRiskConsequencesInput input);

        Task<GetRiskConsequenceForViewDto> GetRiskConsequenceForView(int id);

        Task<GetRiskConsequenceForEditOutput> GetRiskConsequenceForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRiskConsequenceDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRiskConsequencesToExcel(GetAllRiskConsequencesForExcelInput input);

        Task<List<RiskConsequenceRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown();

    }
}