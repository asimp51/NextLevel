using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.ISMS.Master
{
    public interface ITblAssetSubCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblAssetSubCategoryForViewDto>> GetAll(GetAllTblAssetSubCategoriesInput input);

        Task<GetTblAssetSubCategoryForViewDto> GetTblAssetSubCategoryForView(int id);

		Task<GetTblAssetSubCategoryForEditOutput> GetTblAssetSubCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblAssetSubCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblAssetSubCategoriesToExcel(GetAllTblAssetSubCategoriesForExcelInput input);

		
		Task<List<TblAssetSubCategoryTblAssetCategoryLookupTableDto>> GetAllTblAssetCategoryForTableDropdown();
		
    }
}