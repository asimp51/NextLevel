using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.ISMS.Master
{
    public interface ITblITAssetSubCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblITAssetSubCategoryForViewDto>> GetAll(GetAllTblITAssetSubCategoriesInput input);

        Task<GetTblITAssetSubCategoryForViewDto> GetTblITAssetSubCategoryForView(int id);

		Task<GetTblITAssetSubCategoryForEditOutput> GetTblITAssetSubCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblITAssetSubCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblITAssetSubCategoriesToExcel(GetAllTblITAssetSubCategoriesForExcelInput input);

		
		Task<List<TblITAssetSubCategoryTblAssetCategoryLookupTableDto>> GetAllTblAssetCategoryForTableDropdown();
		
    }
}