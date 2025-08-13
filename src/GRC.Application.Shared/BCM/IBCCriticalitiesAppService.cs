using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBCCriticalitiesAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCCriticalityForViewDto>> GetAll(GetAllBCCriticalitiesInput input);

        Task<GetBCCriticalityForEditOutput> GetBCCriticalityForEdit(EntityDto input);
        Task<GetBCCriticalityForEditOutput> GetAllBCCriticality();
        Task CreateOrEdit(CreateOrEditBCCriticalityDto input);
        Task UpdateCriticality(List<UpdateBCCriticalityDto> input);
        Task UpdatePrioritize(UpdatePrioritizeDto input);
        Task SwapPriorities(SwapPrioritiesDto input);
        Task Delete(EntityDto input);

    }
}