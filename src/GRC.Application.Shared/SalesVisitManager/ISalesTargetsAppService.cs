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
    public interface ISalesTargetsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesTargetForViewDto>> GetAll(GetAllSalesTargetsInput input);

        Task<GetSalesTargetForEditOutput> GetSalesTargetForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesTargetDto input);

        Task Delete(EntityDto input);

        Task<List<SalesTargetUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<SalesTargetSalesTeamLookupTableDto>> GetAllSalesTeamForTableDropdown();

    }
}