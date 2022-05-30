using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Analytics.Dtos;
using GRC.Dto;


namespace GRC.Analytics
{
    public interface IAnayticsCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetAnayticsCategoryForViewDto>> GetAll(GetAllAnayticsCategoriesInput input);
        Task<ListResultDto<AnayticsCategoryDto>> GetAnayticsCategories();
        Task<GetAnayticsCategoryForViewDto> GetAnayticsCategoryForView(int id);

		Task<GetAnayticsCategoryForEditOutput> GetAnayticsCategoryForEdit(EntityDto input);

        Task<AnayticsCategoryDto> CreateOrEdit(CreateOrEditAnayticsCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetAnayticsCategoriesToExcel(GetAllAnayticsCategoriesForExcelInput input);

		
    }
}