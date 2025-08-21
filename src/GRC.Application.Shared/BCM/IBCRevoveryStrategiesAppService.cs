using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBCRevoveryStrategiesAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCRevoveryStrategyForViewDto>> GetAll(GetAllBCRevoveryStrategiesInput input);

        Task<GetBCRevoveryStrategyForEditOutput> GetBCRevoveryStrategyForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBCRevoveryStrategyDto input);

        Task Delete(EntityDto input);

    }
}