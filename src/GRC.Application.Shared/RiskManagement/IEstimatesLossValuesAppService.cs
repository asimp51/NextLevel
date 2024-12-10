using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;

namespace GRC.RiskManagement
{
    public interface IEstimatesLossValuesAppService : IApplicationService
    {
        Task<PagedResultDto<GetEstimatesLossValueForViewDto>> GetAll(GetAllEstimatesLossValuesInput input);

        Task<GetEstimatesLossValueForViewDto> GetEstimatesLossValueForView(int id);

        Task<GetEstimatesLossValueForEditOutput> GetEstimatesLossValueForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditEstimatesLossValueDto input);

        Task Delete(EntityDto input);

    }
}