using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.KPIManagement
{
    public interface IKPIEntriesAppService : IApplicationService
    {
        Task<PagedResultDto<GetKPIEntryForViewDto>> GetAll(GetAllKPIEntriesInput input);

        Task<GetKPIEntryForViewDto> GetKPIEntryForView(int id);

        Task<GetKPIEntryForEditOutput> GetKPIEntryForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditKPIEntryDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetKPIEntriesToExcel(GetAllKPIEntriesForExcelInput input);

        Task<List<KPIEntryKPILookupTableDto>> GetAllKPIForTableDropdown();

    }
}