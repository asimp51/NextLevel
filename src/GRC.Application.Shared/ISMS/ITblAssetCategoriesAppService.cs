using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ISMS.Dtos;
using GRC.Dto;


namespace GRC.ISMS
{
    public interface ITblAssetCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblAssetCategoryForViewDto>> GetAll(GetAllTblAssetCategoriesInput input);

        Task<GetTblAssetCategoryForViewDto> GetTblAssetCategoryForView(int id);

		Task<GetTblAssetCategoryForEditOutput> GetTblAssetCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblAssetCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblAssetCategoriesToExcel(GetAllTblAssetCategoriesForExcelInput input);

		
    }
}