using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.MRM.Dtos;

namespace GRC.BCM
{
    public interface IBCExercisesAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCExerciseForViewDto>> GetAll(GetAllBCExercisesInput input);
        Task<GetBCExerciseForEditOutput> GetExercise(EntityDto input);
        Task<GetBCExerciseForEditOutput> GetBCExerciseForEdit(EntityDto input);
        Task ExecuteExercise(CreateOrEditBCExerciseDto1 input);
        Task CreateOrEdit(CreateOrEditBCExerciseDto input);

        Task Delete(EntityDto input);

        Task<List<BCExerciseExerciseTypeLookupTableDto>> GetAllExerciseTypeForTableDropdown();

        Task<List<BCExerciseDifficultyTypeLookupTableDto>> GetAllDifficultyTypeForTableDropdown();

        Task<List<BCExerciseBCPlanLookupTableDto>> GetAllBCPlanForTableDropdown();

        Task<IEnumerable<Employee>> UserListWithDepartment();

    }
}