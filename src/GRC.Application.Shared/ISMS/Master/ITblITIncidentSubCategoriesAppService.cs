using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.ISMS.Master
{
    public interface ITblITIncidentSubCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblITIncidentSubCategoryForViewDto>> GetAll(GetAllTblITIncidentSubCategoriesInput input);

        Task<GetTblITIncidentSubCategoryForViewDto> GetTblITIncidentSubCategoryForView(int id);

		Task<GetTblITIncidentSubCategoryForEditOutput> GetTblITIncidentSubCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblITIncidentSubCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblITIncidentSubCategoriesToExcel(GetAllTblITIncidentSubCategoriesForExcelInput input);

		
		Task<List<TblITIncidentSubCategoryTblITIncidentCategoryLookupTableDto>> GetAllTblITIncidentCategoryForTableDropdown();
		
    }
}