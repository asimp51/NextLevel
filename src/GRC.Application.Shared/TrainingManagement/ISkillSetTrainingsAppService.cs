using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.TrainingManagement
{
    public interface ISkillSetTrainingsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSkillSetTrainingForViewDto>> GetAll(GetAllSkillSetTrainingsInput input);

        Task<GetSkillSetTrainingForViewDto> GetSkillSetTrainingForView(int id);

        Task<GetSkillSetTrainingForEditOutput> GetSkillSetTrainingForEdit(EntityDto input);

        Task<GetSkillSetTrainingForViewDto> GetSkillSetTraining(int? id);
        Task CreateOrEdit(CreateOrEditSkillSetTrainingDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetSkillSetTrainingsToExcel(GetAllSkillSetTrainingsForExcelInput input);

        Task<List<SkillSetTrainingSkillSetLookupTableDto>> GetAllSkillSetForTableDropdown();

        Task<List<SkillSetTrainingTrainingLookupTableDto>> GetAllTrainingForTableDropdown();

    }
}