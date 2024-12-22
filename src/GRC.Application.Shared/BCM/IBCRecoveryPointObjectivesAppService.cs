using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBCRecoveryPointObjectivesAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCRecoveryPointObjectiveForViewDto>> GetAll(GetAllBCRecoveryPointObjectivesInput input);

        Task<GetBCRecoveryPointObjectiveForEditOutput> GetBCRecoveryPointObjectiveForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBCRecoveryPointObjectiveDto input);

        Task Delete(EntityDto input);

    }
}