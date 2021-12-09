using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Dtos;
using GRC.Dto;


namespace GRC.HSE
{
    public interface IHSECategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetHSECategoryForViewDto>> GetAll(GetAllHSECategoriesInput input);

        Task<GetHSECategoryForViewDto> GetHSECategoryForView(int id);

		Task<GetHSECategoryForEditOutput> GetHSECategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditHSECategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetHSECategoriesToExcel(GetAllHSECategoriesForExcelInput input);
        Task<object> UpdateCategory(CreateOrEditHSECategoryDto input);

        Task<object> UpdateCategory1(CreateOrEditHSECategoryDto input);

    }
}