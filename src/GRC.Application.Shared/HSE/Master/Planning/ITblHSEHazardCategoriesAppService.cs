using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEHazardCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEHazardCategoryForViewDto>> GetAll(GetAllTblHSEHazardCategoriesInput input);

        Task<GetTblHSEHazardCategoryForViewDto> GetTblHSEHazardCategoryForView(int id);

		Task<GetTblHSEHazardCategoryForEditOutput> GetTblHSEHazardCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEHazardCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEHazardCategoriesToExcel(GetAllTblHSEHazardCategoriesForExcelInput input);

		
    }
}