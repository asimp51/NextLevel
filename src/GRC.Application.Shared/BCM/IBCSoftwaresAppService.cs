using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.BCM
{
    public interface IBCSoftwaresAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCSoftwareForViewDto>> GetAll(GetAllBCSoftwaresInput input);

        Task<GetBCSoftwareForEditOutput> GetBCSoftwareForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBCSoftwareDto input);

        Task Delete(EntityDto input);

        Task<List<BCSoftwareVendorLookupTableDto>> GetAllVendorForTableDropdown();

    }
}