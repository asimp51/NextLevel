using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.RiskManagement.Dtos;

namespace GRC.OrganizationContext
{
    public interface IInterestedPartiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInterestedPartyForViewDto>> GetAll(GetAllInterestedPartiesInput input);

        Task<GetInterestedPartyForViewDto> GetInterestedPartyForView(int id);
        Task<List<RiskOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

        Task<GetInterestedPartyForEditOutput> GetInterestedPartyForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInterestedPartyDto input);
        Task<List<InterestedPartyIssueDto>> GetAllInterestedPartiesIssues(int id);

        Task Delete(EntityDto input);

		Task<FileDto> GetInterestedPartiesToExcel(GetAllInterestedPartiesForExcelInput input);

		
    }
}