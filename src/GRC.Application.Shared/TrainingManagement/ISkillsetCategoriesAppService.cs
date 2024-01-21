using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;

namespace GRC.TrainingManagement
{
    public interface ISkillsetCategoriesAppService : IApplicationService
    {
        Task<PagedResultDto<GetSkillsetCategoryForViewDto>> GetAll(GetAllSkillsetCategoriesInput input);

        Task<GetSkillsetCategoryForViewDto> GetSkillsetCategoryForView(int id);

        Task<GetSkillsetCategoryForEditOutput> GetSkillsetCategoryForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSkillsetCategoryDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetSkillsetCategoriesToExcel(GetAllSkillsetCategoriesForExcelInput input);

    }
}