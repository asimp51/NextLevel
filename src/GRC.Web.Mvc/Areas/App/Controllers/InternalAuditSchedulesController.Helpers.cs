using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using Microsoft.EntityFrameworkCore;

namespace GRC.Web.Areas.App.Controllers
{
    // Partial class to extend InternalAuditSchedulesController with helper methods
    public partial class InternalAuditSchedulesController
    {
        /// <summary>
        /// Optimized method to prepare Department Hierarchy data for dual listbox
        /// </summary>
        private List<DepartmentHierarchyItem> PrepareDepartmentHierarchyData()
        {
            // Single optimized query with projection
            var departmentData = _organizationUnitRepository.GetAll()
                .Select(orgUnit => new
                {
                    orgUnit.Id,
                    orgUnit.ParentId,
                    orgUnit.DisplayName,
                    HasChildren = _organizationUnitRepository.GetAll()
                        .Any(o => o.ParentId == orgUnit.Id)
                })
                .ToList()
                .Select(item => new DepartmentHierarchyItem
                {
                    Id = item.Id.ToString(),
                    ParentId = item.ParentId?.ToString(),
                    DepartmentId = item.Id,
                    DisplayName = item.DisplayName,
                    HasChildren = item.HasChildren,
                    Expanded = true,
                    Selectable = item.ParentId != null // Only departments selectable, not top-level companies
                })
                .ToList();

            return departmentData;
        }

        /// <summary>
        /// Optimized method to prepare Audit Criteria data grouped by Audit Type
        /// Uses static audit type names instead of database lookup
        /// </summary>
        private List<AuditCriteriaItem> PrepareAuditCriteriaData()
        {
            // Static audit types (no database query needed)
            var auditTypes = new Dictionary<int, string>
            {
                { 1, "Internal Audit" },
                { 2, "Operational Audit" },
                { 3, "Financial Audit" },
                { 4, "Supply Chain Audit" },
                { 5, "Customer Audit" },
                { 6, "External Audit" }
            };

            // Single query - only fetch criteria, map audit type names from static dictionary
            var criteriaData = _ltAuditCriteriaRepository.GetAll()
                .Select(criteria => new AuditCriteriaItem
                {
                    Id = criteria.Id,
                    DisplayName = criteria.AuditCriteriaName,
                    AuditTypeId = criteria.LTAuditTypeId,
                    AuditTypeName = auditTypes.ContainsKey(criteria.LTAuditTypeId)
                        ? auditTypes[criteria.LTAuditTypeId]
                        : "Unknown"
                })
                .ToList();

            return criteriaData;
        }

        /// <summary>
        /// Get selected departments for an audit schedule (edit mode)
        /// </summary>
        private async Task<List<long>> GetSelectedDepartmentsAsync(int scheduleId)
        {
            return await _internalAuditScheduleDepartmentsRepository.GetAll()
                .Where(o => o.InternalAuditScheduleId == scheduleId)
                .Select(o => o.OrganizationUnitId)
                .ToListAsync();
        }

        /// <summary>
        /// Get selected audit criteria for an audit schedule (edit mode)
        /// </summary>
        private async Task<List<int>> GetSelectedAuditCriteriaAsync(int scheduleId)
        {
            return await _internalAuditScheduleAuditCriteriasRepository.GetAll()
                .Where(o => o.InternalAuditScheduleId == scheduleId)
                .Select(o => o.LTAuditCriteriaId)
                .ToListAsync();
        }

        /// <summary>
        /// OPTIMIZED CreateOrEdit method - Replace lines 131-158 in main controller
        /// </summary>
        public async Task<Microsoft.AspNetCore.Mvc.ActionResult> CreateOrEditOptimized(int? id)
        {
            GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput;
            List<long> memberedOrganizationUnits = null;
            List<int> memberedAuditCriteria = null;
            int auditTypeId = 1; // Default to Internal Audit

            if (id.HasValue)
            {
                // Fetch audit schedule for edit
                getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService
                    .GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)id });

                auditTypeId = getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId;

                // Parallel fetch of selected departments and criteria for better performance
                var departmentsTask = GetSelectedDepartmentsAsync(id.Value);
                var criteriaTask = GetSelectedAuditCriteriaAsync(id.Value);

                await Task.WhenAll(departmentsTask, criteriaTask);

                memberedOrganizationUnits = departmentsTask.Result;
                memberedAuditCriteria = criteriaTask.Result;
            }
            else
            {
                // Create mode
                getInternalAuditScheduleForEditOutput = new GetInternalAuditScheduleForEditOutput
                {
                    InternalAuditSchedule = new CreateOrEditInternalAuditScheduleDto()
                };

                getInternalAuditScheduleForEditOutput.InternalAuditSchedule.Date = DateTime.Now;
                getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId = auditTypeId;
            }

            // Prepare dual listbox data (cached or optimized queries)
            var departmentData = PrepareDepartmentHierarchyData();
            var criteriaData = PrepareAuditCriteriaData();

            var viewModel = new CreateOrEditInternalAuditScheduleViewModel()
            {
                InternalAuditSchedule = getInternalAuditScheduleForEditOutput.InternalAuditSchedule,
                AuditType = auditTypeId,
                DepartmentData = departmentData,
                CriteriaData = criteriaData,
                MemberedOrganizationUnits = memberedOrganizationUnits ?? new List<long>(),
                MemberedAuditCriteria = memberedAuditCriteria ?? new List<int>()
            };

            return View("CreateOrEdit", viewModel);
        }
    }
}
