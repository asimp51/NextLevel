using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.KPIManagement
{
    public interface IKPIFormulaDependenciesAppService : IApplicationService
    {
        Task<PagedResultDto<GetKPIFormulaDependencyForViewDto>> GetAll(GetAllKPIFormulaDependenciesInput input);

        Task<GetKPIFormulaDependencyForEditOutput> GetKPIFormulaDependencyForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditKPIFormulaDependencyDto input);

        Task Delete(EntityDto input);

        Task<List<KPIFormulaDependencyKPILookupTableDto>> GetAllKPIForTableDropdown();

    }
}