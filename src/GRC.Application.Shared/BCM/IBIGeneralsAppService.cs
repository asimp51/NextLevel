using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.BCM
{
    public interface IBIGeneralsAppService : IApplicationService
    {
        Task<PagedResultDto<GetBIGeneralForViewDto>> GetAll(GetAllBIGeneralsInput input);

        Task<GetBIGeneralForEditOutput> GetBIGeneralForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBIGeneralDto input);

        Task Delete(EntityDto input);

        Task<List<BIGeneralUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<BIGeneralBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown();

    }
}