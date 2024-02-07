using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;

namespace GRC.TrainingManagement
{
    public interface ISkillSetResultsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSkillSetResultForViewDto>> GetAll(GetAllSkillSetResultsInput input);

        Task<GetSkillSetResultForViewDto> GetSkillSetResultForView(int id);

        Task<GetSkillSetResultForEditOutput> GetSkillSetResultForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSkillSetResultDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetSkillSetResultsToExcel(GetAllSkillSetResultsForExcelInput input);

    }
}