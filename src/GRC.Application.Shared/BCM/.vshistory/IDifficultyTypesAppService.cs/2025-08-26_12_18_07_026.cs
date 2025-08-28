using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCN.Dtos;
using GRC.Dto;

namespace GRC.BCN
{
    public interface IDifficultyTypesAppService : IApplicationService
    {
        Task<PagedResultDto<GetDifficultyTypeForViewDto>> GetAll(GetAllDifficultyTypesInput input);

        Task<GetDifficultyTypeForEditOutput> GetDifficultyTypeForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditDifficultyTypeDto input);

        Task Delete(EntityDto input);

    }
}