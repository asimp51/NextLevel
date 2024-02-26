using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.InternalAudit
{
    public interface IInternalAuditActivityDepartmentsAppService : IApplicationService
    {
        Task<PagedResultDto<GetInternalAuditActivityDepartmentForViewDto>> GetAll(GetAllInternalAuditActivityDepartmentsInput input);

        Task<GetInternalAuditActivityDepartmentForViewDto> GetInternalAuditActivityDepartmentForView(int id);

        Task<GetInternalAuditActivityDepartmentForEditOutput> GetInternalAuditActivityDepartmentForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditInternalAuditActivityDepartmentDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetInternalAuditActivityDepartmentsToExcel(GetAllInternalAuditActivityDepartmentsForExcelInput input);

        Task<List<InternalAuditActivityDepartmentOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

        Task<List<InternalAuditActivityDepartmentInternalAuditActivityLookupTableDto>> GetAllInternalAuditActivityForTableDropdown();

    }
}