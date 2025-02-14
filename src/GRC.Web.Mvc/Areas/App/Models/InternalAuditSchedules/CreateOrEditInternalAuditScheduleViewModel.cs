using GRC.InternalAudit.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using Abp.Organizations;
using GRC.LookUps.Dtos;
using GRC.Authorization.Users;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.InternalAuditSchedules
{
    public class CreateOrEditInternalAuditScheduleViewModel
    {
       public CreateOrEditInternalAuditScheduleDto InternalAuditSchedule { get; set; }

        public List<OrganizationUnit> AllOrganizationUnits { get; set; }
        public List<User> Auditors { get; set; }
        public List<User> AuditorTeam { get; set; }
         
        public int AuditType { get; set; }

        public List<long> MemberedOrganizationUnits { get; set; }


        public List<LTAuditCriteriaLTAuditTypeLookupTableDto> AuditCriteria { get; set; }

        public List<int> MemberedAuditCriteria { get; set; }

        public IEnumerable<SelectListItem> InternalAuditSchedulesOrganizationUnitWithDepartmentList { get; set; }

        public bool IsEditMode => InternalAuditSchedule.Id.HasValue;
        public long[] OrganizationUnits { get; set; }

    }
}