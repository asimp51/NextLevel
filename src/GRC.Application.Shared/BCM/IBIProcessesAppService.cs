using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.BCM
{
    public interface IBIProcessesAppService : IApplicationService
    {
        Task UpdateGeneral(CreateOrEditBIProcessDto input);
        Task<PagedResultDto<GetBIProcessForViewDto>> GetAll(GetAllBIProcessesInput input);
        Task<GetBIProcessForEditOutput> GetAllBIProcess(long[] Departments, int? type);
            Task<GetBIProcessForEditOutput> GetBIProcessForEdit(EntityDto input);
        Task<GetBIProcessForEditOutput> GetProcessForView(int id);
        Task CreateOrEdit(CreateOrEditBIProcessDto input);

        Task Delete(EntityDto input);

        Task<List<BIProcessOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
        Task<List<BIProcessBusinessImpactLookupTableDto>> GetAllBusinessImpactForTableDropdown();
        Task<object> GetProcessesGroupedByDepartment(long[] departmentIds);
    }
}