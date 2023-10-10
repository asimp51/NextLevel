using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.InternalAudit
{
    public interface IInternalAuditActivitiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditActivityForViewDto>> GetAll(GetAllInternalAuditActivitiesInput input);

        Task<GetInternalAuditActivityForViewDto> GetInternalAuditActivityForView(int id);

		Task<GetInternalAuditActivityForEditOutput> GetInternalAuditActivityForEdit(EntityDto input);
        Task<List<AuditActivityOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown(int? id);

        Task<object> CreateOrEdit(CreateOrEditInternalAuditActivityDto input);
        Task<IEnumerable<SelectListItem>> UserListWithDepartment();

        Task Delete(EntityDto input);
        Task DeleteActivities(EntityDto input);


    }
}