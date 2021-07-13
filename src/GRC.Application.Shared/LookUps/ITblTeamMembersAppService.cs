using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Lookups.Dtos;
using GRC.Dto;
using System.Collections.Generic;


namespace GRC.Lookups
{
    public interface ITblTeamMembersAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblTeamMemberForViewDto>> GetAll(GetAllTblTeamMembersInput input);

        Task<GetTblTeamMemberForViewDto> GetTblTeamMemberForView(int id);

		Task<GetTblTeamMemberForEditOutput> GetTblTeamMemberForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblTeamMemberDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblTeamMembersToExcel(GetAllTblTeamMembersForExcelInput input);

		Task<object> GetAllTeam(int? TeamId);

		Task<List<TblTeamMemberTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();
		
    }
}