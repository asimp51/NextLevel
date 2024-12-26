using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBIProcessesAppService : IApplicationService
    {
        Task<PagedResultDto<GetBIProcessForViewDto>> GetAll(GetAllBIProcessesInput input);

        Task<GetBIProcessForEditOutput> GetBIProcessForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBIProcessDto input);

        Task Delete(EntityDto input);

    }
}