using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using GRC.MRM.Dtos;
using GRC.ObjectiveManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.BCM
{
    public interface IBIGeneralsAppService : IApplicationService
    {
        Task<PagedResultDto<GetBIGeneralForViewDto>> GetAll(GetAllBIGeneralsInput input);

        Task<CreateOrEditBIGeneralDto> GetBIGeneralForEdit(int Id);

        Task CreateOrEdit(CreateOrEditBIGeneralDto input);

        Task Delete(EntityDto input);
        Task<List<BIVendorVendorLookupTableDto>> GetAllVendorForTableDropdown();
        Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown();
        Task<string> GetBCMatrix();
        Task<List<string>> GetAllBCCriticality();
        Task<List<CreateOrEditBCResourceDto>> GetBCAllResource();
        Task<IEnumerable<Employee>> GetAllUserForTableDropdown();
        Task<List<CreateOrEditBIVendorDto>> GetVendors(int ProcessId);
        Task<List<BIGeneralBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown();
        Task<List<ObjectiveTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();
        Task UpdateProcessDependencies(int processId, string upstreamJson, string downstreamJson, string dependenciesJson = null);
     //   Task<DependencyDataDto> GetProcessDependencies(ProcessDependencyInputDto input);
    }
}