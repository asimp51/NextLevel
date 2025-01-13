using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.BCM
{
    public interface IBIVendorsAppService : IApplicationService
    {
        Task<PagedResultDto<GetBIVendorForViewDto>> GetAll(GetAllBIVendorsInput input);

        Task<GetBIVendorForEditOutput> GetBIVendorForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBIVendorDto input);

        Task Delete(EntityDto input);

        Task<List<BIVendorBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown();

        Task<List<BIVendorVendorLookupTableDto>> GetAllVendorForTableDropdown();

    }
}