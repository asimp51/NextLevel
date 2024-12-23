using System;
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

        Task CreateOrEdit(CreateOrEditBCCriticalityDto input);

        Task Delete(EntityDto input);

    }
}