using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Common.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Common
{
    public interface IRecordPermissionsAppService : IApplicationService
    {
        Task<PagedResultDto<GetRecordPermissionForViewDto>> GetAll(GetAllRecordPermissionsInput input);

        Task<GetRecordPermissionForViewDto> GetRecordPermissionForView(int id);

        Task<GetRecordPermissionForEditOutput> GetRecordPermissionForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRecordPermissionDto input);
		Task<IEnumerable<SelectListItem>> UserListWithDepartment();

		Task Delete(EntityDto input);

        Task<FileDto> GetRecordPermissionsToExcel(GetAllRecordPermissionsForExcelInput input);

        Task<List<RecordPermissionUserLookupTableDto>> GetAllUserForTableDropdown();

    }
}