using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IIssueCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetIssueCategoryForViewDto>> GetAll(GetAllIssueCategoriesInput input);

        Task<GetIssueCategoryForViewDto> GetIssueCategoryForView(int id);

		Task<GetIssueCategoryForEditOutput> GetIssueCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditIssueCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetIssueCategoriesToExcel(GetAllIssueCategoriesForExcelInput input);

		
    }
}