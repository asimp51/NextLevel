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

        // NEW - Dynamic AuditTypes from database for dropdown
        public List<LTAuditTypeDto> AuditTypes { get; set; }

        // SelectList for dropdown helper
        public SelectList AuditTypesSelectList { get; set; }

        public List<long> MemberedOrganizationUnits { get; set; }


        public List<LTAuditCriteriaLTAuditTypeLookupTableDto> AuditCriteria { get; set; }

        public List<int> MemberedAuditCriteria { get; set; }

        public IEnumerable<SelectListItem> InternalAuditSchedulesOrganizationUnitWithDepartmentList { get; set; }

        public bool IsEditMode => InternalAuditSchedule.Id.HasValue;
        public long[] OrganizationUnits { get; set; }

        // Data for Department Dual Listbox (OrganizationUnit hierarchy grouped by Company)
        public List<DepartmentHierarchyItem> DepartmentData { get; set; }

        // Data for Audit Criteria Dual Listbox (Grouped by Audit Type)
        public List<AuditCriteriaItem> CriteriaData { get; set; }

    }

    // Helper class for Department hierarchy (OrganizationUnits with parent-child relationship)
    public class DepartmentHierarchyItem
    {
        public string Id { get; set; }
        public string ParentId { get; set; }
        public long DepartmentId { get; set; }
        public string DisplayName { get; set; }
        public bool HasChildren { get; set; }
        public bool Expanded { get; set; }
        public bool Selectable { get; set; }  // Companies not selectable, only departments
    }

    // Helper class for Audit Criteria with grouping by Audit Type
    public class AuditCriteriaItem
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public int AuditTypeId { get; set; }
        public string AuditTypeName { get; set; }
    }
}