using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.DocumentControl
{
    public interface IFormEntriesAppService : IApplicationService
    {
        Task<PagedResultDto<GetFormEntryForViewDto>> GetAll(GetAllFormEntriesInput input);

        Task<GetFormEntryForViewDto> GetFormEntryForView(int id);

        Task<GetFormEntryForEditOutput> GetFormEntryForEdit(EntityDto input);
        Task<List<FormFileDto>> GetAllFormFiles(int? id);

		Task<int> CreateOrEdit(CreateOrEditFormEntryDto1 input);

        Task Delete(EntityDto input);

        Task<FileDto> GetFormEntriesToExcel(GetAllFormEntriesForExcelInput input);

        Task<List<FormEntryFormBuilderLookupTableDto>> GetAllFormBuilderForTableDropdown();

    }
}