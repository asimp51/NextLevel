using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

using System.Threading.Tasks;

namespace GRC.BCM
{
    public interface IBCPlansAppService : IApplicationService
    {
        Task<List<BCPlanVendorLookupTableDto>> GetAllVendorForTableDropdown();
        Task<List<BCPlanBIProcessGroupedLookupTableDto>> GetAllBIProcessGroupedForTableDropdown();
        Task<PagedResultDto<GetBCPlanForViewDto>> GetAll(GetAllBCPlansInput input);
        Task<string> UploadDocument(IFormFile file, string path);
        Task<GetBCPlanForEditOutput> GetBCPlanForEdit(EntityDto input);
        Task<IEnumerable<Employee>> UserListWithDepartment();
        Task<object> CreateOrEdit(CreateOrEditBCPlanDto input);

        Task Delete(EntityDto input);

        Task<List<BCPlanTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();

        Task<List<BCPlanBCRevoveryStrategyLookupTableDto>> GetAllBCRevoveryStrategyForTableDropdown();

        Task<List<BCPlanBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown();

        Task<List<ProcessWithRTODto>> GetProcessesWithRTO(int[] processIds);

        Task<List<TeamDetailDto>> GetTeamDetails(int[] teamIds);

        Task<List<VendorDetailDto>> GetVendorDetails(int[] vendorIds);

        Task<List<object>> GetBCPlanFiles(int bcPlanId);
        Task<Tuple<Byte[], string>> DownloadDocument(string url);

        Task<bool> DeleteDocument(string Uri);
    }
}