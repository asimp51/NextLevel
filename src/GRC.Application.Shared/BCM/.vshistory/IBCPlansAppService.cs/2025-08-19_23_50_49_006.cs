using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.BCM
{
    public interface IBCPlansAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCPlanForViewDto>> GetAll(GetAllBCPlansInput input);

        Task<GetBCPlanForEditOutput> GetBCPlanForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBCPlanDto input);

        Task Delete(EntityDto input);

        Task<List<BCPlanTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();

        Task<List<BCPlanBCRevoveryStrategyLookupTableDto>> GetAllBCRevoveryStrategyForTableDropdown();

        Task<List<BCPlanBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown();

    }
}