using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IIncidentCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIncidentCategoryForViewDto>> GetAll(GetAllIncidentCategoriesInput input);

        Task<GetIncidentCategoryForViewDto> GetIncidentCategoryForView(int id);

		Task<GetIncidentCategoryForEditOutput> GetIncidentCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIncidentCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIncidentCategoriesToExcel(GetAllIncidentCategoriesForExcelInput input);

		
    }
}