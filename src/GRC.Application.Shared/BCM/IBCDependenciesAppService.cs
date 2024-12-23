using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBCDependenciesAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCDependencyForViewDto>> GetAll(GetAllBCDependenciesInput input);

        Task<GetBCDependencyForEditOutput> GetBCDependencyForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBCDependencyDto input);

        Task Delete(EntityDto input);

    }
}