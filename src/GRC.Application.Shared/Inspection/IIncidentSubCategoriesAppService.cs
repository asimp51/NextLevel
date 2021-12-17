using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Inspection
{
    public interface IIncidentSubCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentSubCategoryForViewDto>> GetAll(GetAllIncidentSubCategoriesInput input);

        Task<GetIncidentSubCategoryForViewDto> GetIncidentSubCategoryForView(int id);

		Task<GetIncidentSubCategoryForEditOutput> GetIncidentSubCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentSubCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentSubCategoriesToExcel(GetAllIncidentSubCategoriesForExcelInput input);

		
		Task<List<IncidentSubCategoryIncidentCategoryLookupTableDto>> GetAllIncidentCategoryForTableDropdown();
		
    }
}