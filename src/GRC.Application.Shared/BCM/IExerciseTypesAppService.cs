using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IExerciseTypesAppService : IApplicationService
    {
        Task<PagedResultDto<GetExerciseTypeForViewDto>> GetAll(GetAllExerciseTypesInput input);

        Task<GetExerciseTypeForEditOutput> GetExerciseTypeForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditExerciseTypeDto input);

        Task Delete(EntityDto input);

    }
}