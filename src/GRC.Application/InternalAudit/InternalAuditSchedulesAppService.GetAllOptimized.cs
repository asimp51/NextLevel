using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Linq.Extensions;
using GRC.InternalAudit.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using GRC.Authorization.Roles;
using GRC.QMS.App.InternalAudit.Dtos;

namespace GRC.InternalAudit
{
    /// <summary>
    /// OPTIMIZED GetAll method for InternalAuditSchedulesAppService
    /// </summary>
    public partial class InternalAuditSchedulesAppService
    {
        /// <summary>
        /// OPTIMIZED GetAll - Replace existing method (lines 108-200)
        /// MAJOR FIX: Eliminates N+1 query problem with proper joins
        /// </summary>
        public async Task<PagedResultDto<GetInternalAuditScheduleForViewDto>> GetAllOptimized(GetAllInternalAuditSchedulesInput input)
        {
            // OPTIMIZATION 1: Check user role ONCE, not for every record
            var isAuditor = await IsCurrentUserAuditorAsync();

            // OPTIMIZATION 2: Apply filters with deferred execution
            var filteredInternalAuditSchedules = _internalAuditScheduleRepository.GetAll()
                .Include(c => c.InternalAuditPlans)
                    .ThenInclude(c => c.InternalAuditPlanChecklists)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e =>
                    e.AuditLocation.Contains(input.Filter) ||
                    e.AuditPurpose.Contains(input.Filter) ||
                    e.OrganizationName.Contains(input.Filter))
                .WhereIf(input.MinAuditTypeIdFilter != null, e => e.AuditTypeId >= input.MinAuditTypeIdFilter)
                .WhereIf(input.MaxAuditTypeIdFilter != null, e => e.AuditTypeId <= input.MaxAuditTypeIdFilter)
                .WhereIf(!string.IsNullOrWhiteSpace(input.AuditLocationFilter), e => e.AuditLocation == input.AuditLocationFilter)
                .WhereIf(!string.IsNullOrWhiteSpace(input.AuditPurposeFilter), e => e.AuditPurpose == input.AuditPurposeFilter)
                .WhereIf(input.MinCustomerIdFilter != null, e => e.CustomerId >= input.MinCustomerIdFilter)
                .WhereIf(input.MaxCustomerIdFilter != null, e => e.CustomerId <= input.MaxCustomerIdFilter)
                .WhereIf(input.MinDateFilter != null, e => e.Date >= input.MinDateFilter)
                .WhereIf(input.MaxDateFilter != null, e => e.Date <= input.MaxDateFilter)
                .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationNameFilter), e => e.OrganizationName == input.OrganizationNameFilter)
                .WhereIf(input.MinSupplierIdFilter != null, e => e.SupplierId >= input.MinSupplierIdFilter)
                .WhereIf(input.MaxSupplierIdFilter != null, e => e.SupplierId <= input.MaxSupplierIdFilter)
                // Status filter: filter by audit schedule status (1=New, 2=InProgress, etc.)
                .WhereIf(input.StatusFilter != null, e => e.Status == input.StatusFilter)
                // Archive filter: if null or false, show non-archived; if true, show archived only
                .WhereIf(input.IsArchiveFilter == null || input.IsArchiveFilter == false, e => e.IsArchive == false)
                .WhereIf(input.IsArchiveFilter == true, e => e.IsArchive == true);

            // Get total count BEFORE pagination
            var totalCount = await filteredInternalAuditSchedules.CountAsync();

            // OPTIMIZATION 3: Apply pagination BEFORE joins
            var pagedAndFilteredInternalAuditSchedules = filteredInternalAuditSchedules
                .OrderBy(input.Sorting ?? "id desc")
                .PageBy(input);

            // OPTIMIZATION 4: Get schedule IDs from paged results
            var scheduleIds = await pagedAndFilteredInternalAuditSchedules
                .Select(s => s.Id)
                .ToListAsync();

            // OPTIMIZATION 5: Load related data with single queries (not N+1)
            // Load all departments for all schedules in ONE query
            var departmentsBySchedule = await (
                from sd in _internalAuditScheduleDepartmentsRepository.GetAll()
                join ou in _organizationUnitRepository.GetAll() on sd.OrganizationUnitId equals ou.Id
                where scheduleIds.Contains(sd.InternalAuditScheduleId)
                select new
                {
                    ScheduleId = sd.InternalAuditScheduleId,
                    DepartmentName = ou.DisplayName
                })
                .ToListAsync();

            var departmentsGrouped = departmentsBySchedule
                .GroupBy(d => d.ScheduleId)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(", ", g.Select(x => x.DepartmentName))
                );

            // Load all criteria for all schedules in ONE query
            var criteriaBySchedule = await (
                from sc in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                join ac in _ltAuditCriteriaRepository.GetAll() on sc.LTAuditCriteriaId equals ac.Id
                where scheduleIds.Contains(sc.InternalAuditScheduleId)
                select new
                {
                    ScheduleId = sc.InternalAuditScheduleId,
                    CriteriaName = ac.AuditCriteriaName
                })
                .ToListAsync();

            var criteriaGrouped = criteriaBySchedule
                .GroupBy(c => c.ScheduleId)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(", ", g.Select(x => x.CriteriaName))
                );

            // OPTIMIZATION 6: Materialize schedules with related data
            var schedules = await pagedAndFilteredInternalAuditSchedules.ToListAsync();

            // Load audit type names with translations for current language (INNER JOIN - only show audit types with translation)
            var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            var auditTypeIds = schedules.Select(s => s.AuditTypeId).Distinct().ToList();

            var auditTypeNames = await (
                from auditType in _ltAuditTypeRepository.GetAll()
                join translation in _autidTypeTranslateRepository.GetAll()
                    on auditType.Id equals translation.CoreId
                where translation.Language == currentLanguage && auditTypeIds.Contains(auditType.Id)
                select new
                {
                    auditType.Id,
                    AuditTypeName = translation.AuditTypeName
                })
                .ToDictionaryAsync(x => x.Id, x => x.AuditTypeName);

            // OPTIMIZATION 7: Map to DTOs (in-memory, no more DB queries)
            var results = schedules.Select(o => new GetInternalAuditScheduleForViewDto
            {
                InternalAuditSchedule = new InternalAuditScheduleDto
                {
                    AuditType = auditTypeNames.ContainsKey(o.AuditTypeId) ? auditTypeNames[o.AuditTypeId] : string.Empty,
                    AuditLocation = o.AuditLocation,
                    AuditPurpose = o.AuditPurpose,
                    CustomerId = o.CustomerId,
                    Date = o.Date,
                    TentativeDate = o.TentativeDate,
                    OrganizationName = o.OrganizationName,
                    CustomerName = o.CustomerName,
                    SupplierName = o.SupplierName,
                    AutoCode = o.AutoCode,
                    SupplierId = o.SupplierId,
                    Id = o.Id,
                    AuditTypeId = o.AuditTypeId,
                    Status = o.Status,
                    CancelReason = o.CancelReason,
                    Procedure = o.Procedure,
                    Control = o.Control,
                    Metrics = o.Metrics,
                    Improvement = o.Improvement,
                    isAuditor = isAuditor // Use pre-calculated value
                },
                AuditCriteria = criteriaGrouped.ContainsKey(o.Id) ? criteriaGrouped[o.Id] : string.Empty,
                OrganizationUnit = departmentsGrouped.ContainsKey(o.Id) ? departmentsGrouped[o.Id] : string.Empty,
                InternalAuditPlan = o.InternalAuditPlans != null ? ObjectMapper.Map<InternalAuditPlanDto>(o.InternalAuditPlans) : null,
                InternalAuditPlanChecklist = o.InternalAuditPlans?.InternalAuditPlanChecklists != null
                    ? ObjectMapper.Map<InternalAuditPlanChecklistDto>(o.InternalAuditPlans.InternalAuditPlanChecklists)
                    : null
            }).ToList();

            return new PagedResultDto<GetInternalAuditScheduleForViewDto>(
                totalCount,
                results
            );
        }

        /// <summary>
        /// Helper method to check if current user is auditor - called ONCE
        /// </summary>
        private async Task<bool> IsCurrentUserAuditorAsync()
        {
            if (!AbpSession.UserId.HasValue)
                return false;

            var auditorRole = await (
                from u in _userRepository.GetAll()
                join ur in _userRoleRepository.GetAll() on u.Id equals ur.UserId
                join r in _roleRepository.GetAll() on ur.RoleId equals r.Id
                where (r.Name == StaticRoleNames.Tenants.Auditor ||
                       r.Name == StaticRoleNames.Tenants.ManagementRepresentative)
                      && u.Id == AbpSession.UserId
                select u)
                .FirstOrDefaultAsync();

            return auditorRole != null;
        }
    }
}
