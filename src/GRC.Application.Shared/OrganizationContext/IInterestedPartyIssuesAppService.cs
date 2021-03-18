using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.OrganizationContext
{
    public interface IInterestedPartyIssuesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInterestedPartyIssueForViewDto>> GetAll(GetAllInterestedPartyIssuesInput input);

        Task<GetInterestedPartyIssueForViewDto> GetInterestedPartyIssueForView(int id);

		//Task<GetInterestedPartyIssueForEditOutput> GetInterestedPartyIssueForEdit(EntityDto input);

		Task CreateOrEdit(List<CreateOrEditInterestedPartyIssueDto> input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInterestedPartyIssuesToExcel(GetAllInterestedPartyIssuesForExcelInput input);

		
		Task<List<InterestedPartyIssueInterestedPartyLookupTableDto>> GetAllInterestedPartyForTableDropdown();
		
    }
}