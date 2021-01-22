using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEHazardSubCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEHazardSubCategoryForViewDto>> GetAll(GetAllTblHSEHazardSubCategoriesInput input);

        Task<GetTblHSEHazardSubCategoryForViewDto> GetTblHSEHazardSubCategoryForView(int id);

		Task<GetTblHSEHazardSubCategoryForEditOutput> GetTblHSEHazardSubCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEHazardSubCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEHazardSubCategoriesToExcel(GetAllTblHSEHazardSubCategoriesForExcelInput input);

		
		Task<List<TblHSEHazardSubCategoryTblHSEHazardCategoryLookupTableDto>> GetAllTblHSEHazardCategoryForTableDropdown();
		
    }
}