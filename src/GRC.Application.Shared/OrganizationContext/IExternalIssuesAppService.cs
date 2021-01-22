using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.OrganizationContext
{
    public interface IExternalIssuesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetExternalIssueForViewDto>> GetAll(GetAllExternalIssuesInput input);

        Task<GetExternalIssueForViewDto> GetExternalIssueForView(int id);

		Task<GetExternalIssueForEditOutput> GetExternalIssueForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditExternalIssueDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetExternalIssuesToExcel(GetAllExternalIssuesForExcelInput input);

		
		Task<List<ExternalIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown();
		
    }
}