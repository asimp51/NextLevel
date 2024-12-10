using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;

namespace GRC.RiskManagement
{
    public interface IEstimatedLossValuesAppService : IApplicationService
    {
        Task<PagedResultDto<GetEstimatedLossValueForViewDto>> GetAll(GetAllEstimatedLossValuesInput input);

        Task<GetEstimatedLossValueForViewDto> GetEstimatedLossValueForView(int id);

        Task<GetEstimatedLossValueForEditOutput> GetEstimatedLossValueForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditEstimatedLossValueDto input);

        Task Delete(EntityDto input);

    }
}