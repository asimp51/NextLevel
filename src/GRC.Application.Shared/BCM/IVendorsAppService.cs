using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IVendorsAppService : IApplicationService
    {
        Task<PagedResultDto<GetVendorForViewDto>> GetAll(GetAllVendorsInput input);

        Task<GetVendorForEditOutput> GetVendorForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditVendorDto input);

        Task Delete(EntityDto input);

    }
}