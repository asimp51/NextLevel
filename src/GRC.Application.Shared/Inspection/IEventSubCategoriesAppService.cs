using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;


namespace GRC.Inspection
{
    public interface IEventSubCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetEventSubCategoryForViewDto>> GetAll(GetAllEventSubCategoriesInput input);

        Task<GetEventSubCategoryForViewDto> GetEventSubCategoryForView(int id);

		Task<GetEventSubCategoryForEditOutput> GetEventSubCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditEventSubCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetEventSubCategoriesToExcel(GetAllEventSubCategoriesForExcelInput input);

		
    }
}