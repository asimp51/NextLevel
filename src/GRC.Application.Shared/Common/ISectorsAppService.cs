using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.RiskManagement.Dtos;

namespace GRC.Common
{
    public interface ISectorsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSectorForViewDto>> GetAll(GetAllSectorsInput input);

        Task<GetSectorForViewDto> GetSectorForView(int id);

        Task<GetSectorForEditOutput> GetSectorForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSectorDto input);

        Task Delete(EntityDto input);
        Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllSector();

        Task<FileDto> GetSectorsToExcel(GetAllSectorsForExcelInput input);

    }
}