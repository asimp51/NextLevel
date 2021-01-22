using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEIncidentCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEIncidentCategoryForViewDto>> GetAll(GetAllTblHSEIncidentCategoriesInput input);

        Task<GetTblHSEIncidentCategoryForViewDto> GetTblHSEIncidentCategoryForView(int id);

		Task<GetTblHSEIncidentCategoryForEditOutput> GetTblHSEIncidentCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEIncidentCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEIncidentCategoriesToExcel(GetAllTblHSEIncidentCategoriesForExcelInput input);

		
    }
}