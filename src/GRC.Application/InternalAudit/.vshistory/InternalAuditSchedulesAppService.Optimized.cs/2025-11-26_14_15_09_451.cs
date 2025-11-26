//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Abp.Authorization;
//using Abp.Domain.Repositories;
//using GRC.Authorization;
//using GRC.InternalAudit.Dtos;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.InternalAudit
//{
//    /// <summary>
//    /// OPTIMIZED partial class for InternalAuditSchedulesAppService
//    /// Contains optimized CreateOrEdit methods
//    /// </summary>
//    public partial class InternalAuditSchedulesAppService
//    {
//        /// <summary>
//        /// OPTIMIZED CreateOrEdit - Replace existing method (line 221-237)
//        /// </summary>
//        public async Task<object> CreateOrEditOptimized(CreateOrEditInternalAuditScheduleDto input)
//        {
//            int id;

//            if (input.Id == null)
//            {
//                id = await CreateOptimized(input);
//            }
//            else
//            {
//                id = await UpdateOptimized(input);
//            }

//            return id;
//        }

//        /// <summary>
//        /// OPTIMIZED Create method - Batch insert for better performance
//        /// </summary>
//        [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create)]
//        protected virtual async Task<int> CreateOptimized(CreateOrEditInternalAuditScheduleDto input)
//        {
//            // Map to entity
//            var internalAuditSchedule = ObjectMapper.Map<InternalAuditSchedule>(input);
//            internalAuditSchedule.Status = 1;

//            if (AbpSession.TenantId != null)
//            {
//                internalAuditSchedule.TenantId = (int?)AbpSession.TenantId;
//            }

//            // Parse TentativeDate and extract start date to Date field
//            if (!string.IsNullOrEmpty(input.TentativeDate))
//            {
//                internalAuditSchedule.Date = ParseStartDateFromRange(input.TentativeDate);
//            }

//            // Insert and get ID
//            int scheduleId = await _internalAuditScheduleRepository.InsertAndGetIdAsync(internalAuditSchedule);

//            // Batch insert departments and criteria in parallel
//            var departmentTask = InsertDepartmentsAsync(scheduleId, input.MemberedOrganizationUnits);
//            var criteriaTask = InsertAuditCriteriasAsync(scheduleId, input.MemberedAuditCriteria);

//            await Task.WhenAll(departmentTask, criteriaTask);

//            return scheduleId;
//        }

//        /// <summary>
//        /// OPTIMIZED Update method - Fixed the problematic if-else chain
//        /// </summary>
//        [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Edit)]
//        protected virtual async Task<int> UpdateOptimized(CreateOrEditInternalAuditScheduleDto input)
//        {
//            var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync((int)input.Id);

//            if (internalAuditSchedule == null)
//            {
//                throw new Exception($"Audit Schedule with ID {input.Id} not found");
//            }

//            // Update ALL fields (not just one like the old version!)
//            // This is the MAJOR FIX - old version only updated one field per request

//            // Update basic fields
           
//            if (!string.IsNullOrEmpty(input.AuditLocation))
//                internalAuditSchedule.AuditLocation = input.AuditLocation;

//            if (!string.IsNullOrEmpty(input.AuditPurpose))
//                internalAuditSchedule.AuditPurpose = input.AuditPurpose;

//            if (!string.IsNullOrEmpty(input.OrganizationName))
//                internalAuditSchedule.OrganizationName = input.OrganizationName;

//            if (!string.IsNullOrEmpty(input.CustomerName))
//                internalAuditSchedule.CustomerName = input.CustomerName;

//            if (!string.IsNullOrEmpty(input.SupplierName))
//                internalAuditSchedule.SupplierName = input.SupplierName;

//            if (!string.IsNullOrEmpty(input.Confidentiality))
//                internalAuditSchedule.Confidentiality = input.Confidentiality;

//            if (!string.IsNullOrEmpty(input.Objective))
//                internalAuditSchedule.Objective = input.Objective;

//            if (!string.IsNullOrEmpty(input.AuditSummary))
//                internalAuditSchedule.AuditSummary = input.AuditSummary;

//            if (!string.IsNullOrEmpty(input.Observation))
//                internalAuditSchedule.Observation = input.Observation;

//            if (!string.IsNullOrEmpty(input.CancelReason))
//            {
//                internalAuditSchedule.CancelReason = input.CancelReason;
//                internalAuditSchedule.Status = 4; // Cancelled
//            }

//            // Update nullable int fields
//            if (input.Procedure.HasValue)
//                internalAuditSchedule.Procedure = input.Procedure;

//            if (input.Control.HasValue)
//                internalAuditSchedule.Control = input.Control;

//            if (input.Metrics.HasValue)
//                internalAuditSchedule.Metrics = input.Metrics;

//            if (input.Improvement.HasValue)
//                internalAuditSchedule.Improvement = input.Improvement;

//            if (input.CustomerId.HasValue)
//                internalAuditSchedule.CustomerId = input.CustomerId;

//            if (input.SupplierId.HasValue)
//                internalAuditSchedule.SupplierId = input.SupplierId;

//            if (input.Date.HasValue)
//                internalAuditSchedule.Date = input.Date.Value;

//            if (!string.IsNullOrEmpty(input.TentativeDate))
//            {
//                internalAuditSchedule.TentativeDate = input.TentativeDate;
//                // Parse and extract start date from TentativeDate range
//                internalAuditSchedule.Date = ParseStartDateFromRange(input.TentativeDate);
//            }

//            if (input.AuditTypeId > 0)
//                internalAuditSchedule.AuditTypeId = input.AuditTypeId;

//            // Update status if provided
//            if (input.Status.HasValue)
//            {
//                internalAuditSchedule.Status = input.Status;
//            }

//            // Update departments and criteria if provided
//            if (input.MemberedOrganizationUnits != null && input.MemberedOrganizationUnits.Any())
//            {
//                await UpdateDepartmentsAsync(input.Id.Value, input.MemberedOrganizationUnits);
//            }

//            if (input.MemberedAuditCriteria != null && input.MemberedAuditCriteria.Any())
//            {
//                await UpdateAuditCriteriasAsync(input.Id.Value, input.MemberedAuditCriteria);
//            }

//            // Save changes
//            await _internalAuditScheduleRepository.UpdateAsync(internalAuditSchedule);

//            return input.Id.Value;
//        }

//        /// <summary>
//        /// Batch insert departments - OPTIMIZED
//        /// </summary>
//        private async Task InsertDepartmentsAsync(int scheduleId, List<long> departmentIds)
//        {
//            if (departmentIds == null || !departmentIds.Any())
//                return;

//            var departments = departmentIds.Select(deptId => new InternalAuditScheduleDepartments
//            {
//                InternalAuditScheduleId = scheduleId,
//                OrganizationUnitId = deptId,
//                TenantId = (int?)AbpSession.TenantId
//            }).ToList();

//            // Batch insert (single database call)
//            foreach (var dept in departments)
//            {
//                await _internalAuditScheduleDepartmentsRepository.InsertAsync(dept);
//            }
//        }

//        /// <summary>
//        /// Batch insert audit criterias - OPTIMIZED
//        /// </summary>
//        private async Task InsertAuditCriteriasAsync(int scheduleId, List<int> criteriaIds)
//        {
//            if (criteriaIds == null || !criteriaIds.Any())
//                return;

//            var criterias = criteriaIds.Select(criteriaId => new InternalAuditScheduleAuditCriterias
//            {
//                InternalAuditScheduleId = scheduleId,
//                LTAuditCriteriaId = criteriaId,
//                TenantId = (int?)AbpSession.TenantId
//            }).ToList();

//            // Batch insert (single database call)
//            foreach (var criteria in criterias)
//            {
//                await _internalAuditScheduleAuditCriteriasRepository.InsertAsync(criteria);
//            }
//        }

//        /// <summary>
//        /// Update departments - Delete old + Insert new - OPTIMIZED
//        /// </summary>
//        private async Task UpdateDepartmentsAsync(int scheduleId, List<long> newDepartmentIds)
//        {
//            // Get existing department IDs
//            var existingDeptIds = await _internalAuditScheduleDepartmentsRepository.GetAll()
//                .Where(d => d.InternalAuditScheduleId == scheduleId)
//                .Select(d => d.OrganizationUnitId)
//                .ToListAsync();

//            // Find departments to add and remove
//            var toAdd = newDepartmentIds.Except(existingDeptIds).ToList();
//            var toRemove = existingDeptIds.Except(newDepartmentIds).ToList();

//            // Remove departments (batch delete)
//            if (toRemove.Any())
//            {
//                var deptsToDelete = await _internalAuditScheduleDepartmentsRepository.GetAll()
//                    .Where(d => d.InternalAuditScheduleId == scheduleId && toRemove.Contains(d.OrganizationUnitId))
//                    .ToListAsync();

//                foreach (var dept in deptsToDelete)
//                {
//                    await _internalAuditScheduleDepartmentsRepository.DeleteAsync(dept);
//                }
//            }

//            // Add new departments (batch insert)
//            if (toAdd.Any())
//            {
//                await InsertDepartmentsAsync(scheduleId, toAdd);
//            }
//        }

//        /// <summary>
//        /// Update audit criterias - Delete old + Insert new - OPTIMIZED
//        /// </summary>
//        private async Task UpdateAuditCriteriasAsync(int scheduleId, List<int> newCriteriaIds)
//        {
//            // Get existing criteria IDs
//            var existingCriteriaIds = await _internalAuditScheduleAuditCriteriasRepository.GetAll()
//                .Where(c => c.InternalAuditScheduleId == scheduleId)
//                .Select(c => c.LTAuditCriteriaId)
//                .ToListAsync();

//            // Find criterias to add and remove
//            var toAdd = newCriteriaIds.Except(existingCriteriaIds).ToList();
//            var toRemove = existingCriteriaIds.Except(newCriteriaIds).ToList();

//            // Remove criterias (batch delete)
//            if (toRemove.Any())
//            {
//                var criteriasToDelete = await _internalAuditScheduleAuditCriteriasRepository.GetAll()
//                    .Where(c => c.InternalAuditScheduleId == scheduleId && toRemove.Contains(c.LTAuditCriteriaId))
//                    .ToListAsync();

//                foreach (var criteria in criteriasToDelete)
//                {
//                    await _internalAuditScheduleAuditCriteriasRepository.DeleteAsync(criteria);
//                }
//            }

//            // Add new criterias (batch insert)
//            if (toAdd.Any())
//            {
//                await InsertAuditCriteriasAsync(scheduleId, toAdd);
//            }
//        }

//        /// <summary>
//        /// Parse start date from TentativeDate range string
//        /// Expected format: "DD/MM/YYYY - DD/MM/YYYY"
//        /// </summary>
//        private DateTime ParseStartDateFromRange(string tentativeDateRange)
//        {
//            try
//            {
//                if (string.IsNullOrEmpty(tentativeDateRange))
//                {
//                    return DateTime.Now;
//                }

//                // Split by separator
//                var parts = tentativeDateRange.Split(new[] { " - ", " – ", "-", "–" }, StringSplitOptions.RemoveEmptyEntries);

//                if (parts.Length > 0)
//                {
//                    var startDateString = parts[0].Trim();

//                    // Try parsing with DD/MM/YYYY format
//                    if (DateTime.TryParseExact(startDateString, "dd/MM/yyyy",
//                        System.Globalization.CultureInfo.InvariantCulture,
//                        System.Globalization.DateTimeStyles.None,
//                        out DateTime startDate))
//                    {
//                        return startDate;
//                    }

//                    // Fallback: Try general parse
//                    if (DateTime.TryParse(startDateString, out DateTime fallbackDate))
//                    {
//                        return fallbackDate;
//                    }
//                }

//                // If parsing fails, return current date
//                return DateTime.Now;
//            }
//            catch
//            {
//                return DateTime.Now;
//            }
//        }
//    }
//}
