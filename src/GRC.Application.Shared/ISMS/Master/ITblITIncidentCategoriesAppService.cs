using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;


namespace GRC.ISMS.Master
{
    public interface ITblITIncidentCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblITIncidentCategoryForViewDto>> GetAll(GetAllTblITIncidentCategoriesInput input);

        Task<GetTblITIncidentCategoryForViewDto> GetTblITIncidentCategoryForView(int id);

		Task<GetTblITIncidentCategoryForEditOutput> GetTblITIncidentCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblITIncidentCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblITIncidentCategoriesToExcel(GetAllTblITIncidentCategoriesForExcelInput input);

		
    }
}