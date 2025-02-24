using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.InternalAudit
{
    public interface IInternalAuditPlansAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditPlanForViewDto>> GetAll(GetAllInternalAuditPlansInput input);

        Task<GetInternalAuditPlanForViewDto> GetInternalAuditPlanForView(int id);

		Task<GetInternalAuditPlanForEditOutput> GetInternalAuditPlanForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditInternalAuditPlanDto input);
        Task SendAndNotify(EntityDto input);


        Task Delete(EntityDto input);
        Task<IEnumerable<SelectListItem>> UserListWithDepartment();
        Task<IEnumerable<SelectListItem>> Auditor();

        Task<string> MemberedOrganizationUnits(int? id);

        Task<string> MemberedAuditCriteria(int? id);

        Task<IEnumerable<Employee>> UserListWithDepartmentEmail();

    }
}