using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.OrganizationContext
{
    public interface ITblQMSIssueCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSIssueCategoryForViewDto>> GetAll(GetAllTblQMSIssueCategoriesInput input);

        Task<GetTblQMSIssueCategoryForViewDto> GetTblQMSIssueCategoryForView(int id);

		Task<GetTblQMSIssueCategoryForEditOutput> GetTblQMSIssueCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSIssueCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSIssueCategoriesToExcel(GetAllTblQMSIssueCategoriesForExcelInput input);

		
    }
}