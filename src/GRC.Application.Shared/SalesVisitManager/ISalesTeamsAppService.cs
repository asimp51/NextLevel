using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public interface ISalesTeamsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesTeamForViewDto>> GetAll(GetAllSalesTeamsInput input);

        Task<GetSalesTeamForEditOutput> GetSalesTeamForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesTeamDto input);

        Task Delete(EntityDto input);

        Task<List<SalesTeamUserLookupTableDto>> GetAllUserForTableDropdown();

    }
}