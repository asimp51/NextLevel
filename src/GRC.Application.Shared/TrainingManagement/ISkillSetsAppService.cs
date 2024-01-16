using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;

namespace GRC.TrainingManagement
{
    public interface ISkillSetsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSkillSetForViewDto>> GetAll(GetAllSkillSetsInput input);

        Task<GetSkillSetForViewDto> GetSkillSetForView(int id);

        Task<GetSkillSetForEditOutput> GetSkillSetForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSkillSetDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetSkillSetsToExcel(GetAllSkillSetsForExcelInput input);

    }
}