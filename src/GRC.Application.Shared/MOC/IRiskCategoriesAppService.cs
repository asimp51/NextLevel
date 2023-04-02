using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MOC.Dtos;
using GRC.Dto;

namespace GRC.MOC
{
    public interface IRiskCategoriesAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskCategoryForViewDto>> GetAll(GetAllRiskCategoriesInput input);

        Task<GetRiskCategoryForViewDto> GetRiskCategoryForView(int id);

        Task<GetRiskCategoryForEditOutput> GetRiskCategoryForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRiskCategoryDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRiskCategoriesToExcel(GetAllRiskCategoriesForExcelInput input);

    }
}