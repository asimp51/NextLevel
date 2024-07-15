using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.DocumentControl
{
    public interface IFormBuildersAppService : IApplicationService
    {
        Task<PagedResultDto<GetFormBuilderForViewDto>> GetAll(GetAllFormBuildersInput input);
        Task<List<GetFormBuilderForViewDto>> GetAllByCategory(int Id);
        Task<string> UploadDocument(FileStream file, string documentFolder);
        Task<IEnumerable<SelectListItem>> UserListWithDepartment();

        Task<List<RecordGroupTypeDto>> GetAllByRecordGroup();
        Task<List<FormEntryDto>> GetAllRecords(int Id);


        Task<GetFormBuilderForViewDto> GetFormBuilderForView(int id);

        Task<GetFormBuilderForEditOutput> GetFormBuilderForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditFormBuilderDto input);

        Task Delete(EntityDto input);
        Task UpdateFavorite(UpdateFavorite input);


        //Task<FileDto> GetFormBuildersToExcel(GetAllFormBuildersForExcelInput input);

        Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();
        Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllRecordGroupForTableDropdown();

    }
}