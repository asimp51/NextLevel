using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public interface ISalesTeamMembersAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesTeamMemberForViewDto>> GetAll(GetAllSalesTeamMembersInput input);

        Task<GetSalesTeamMemberForEditOutput> GetSalesTeamMemberForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesTeamMemberDto input);

        Task Delete(EntityDto input);

        Task<List<SalesTeamMemberUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<SalesTeamMemberSalesTeamLookupTableDto>> GetAllSalesTeamForTableDropdown();

    }
}