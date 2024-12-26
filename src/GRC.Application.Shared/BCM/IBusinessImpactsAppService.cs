using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBusinessImpactsAppService : IApplicationService
    {
        Task<PagedResultDto<GetBusinessImpactForViewDto>> GetAll(GetAllBusinessImpactsInput input);

        Task<GetBusinessImpactForEditOutput> GetBusinessImpactForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBusinessImpactDto input);

        Task Delete(EntityDto input);

    }
}