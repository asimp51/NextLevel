using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.OrganizationContext
{
    public interface IInternalIssuesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalIssueForViewDto>> GetAll(GetAllInternalIssuesInput input);

        Task<GetInternalIssueForViewDto> GetInternalIssueForView(int id);

		Task<GetInternalIssueForEditOutput> GetInternalIssueForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalIssueDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalIssuesToExcel(GetAllInternalIssuesForExcelInput input);

		
		Task<List<InternalIssueIssueCategoryLookupTableDto>> GetAllIssueCategoryForTableDropdown();
		
    }
}