using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.DocumentManagement
{
    public interface IFormBuildersAppService : IApplicationService
    {
        Task<PagedResultDto<GetFormBuilderForViewDto>> GetAll(GetAllFormBuildersInput input);

        Task<GetFormBuilderForViewDto> GetFormBuilderForView(int id);

        Task<GetFormBuilderForEditOutput> GetFormBuilderForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditFormBuilderDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetFormBuildersToExcel(GetAllFormBuildersForExcelInput input);

        Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

    }
}