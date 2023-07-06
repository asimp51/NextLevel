using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.DocumentControl
{
    public interface IFormFilesAppService : IApplicationService
    {
        Task<PagedResultDto<GetFormFileForViewDto>> GetAll(GetAllFormFilesInput input);

        Task<GetFormFileForViewDto> GetFormFileForView(int id);

        Task<GetFormFileForEditOutput> GetFormFileForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditFormFileDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetFormFilesToExcel(GetAllFormFilesForExcelInput input);

        Task<List<FormFileFormEntryLookupTableDto>> GetAllFormEntryForTableDropdown();

    }
}