using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Exporting;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.Organizations;
using GRC.LookUps;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using Abp.Authorization.Users;
using GRC.QMS.InternalAudit.Question;
using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;
using GRC.RiskManagement.Dtos;
using NPOI.SS.Formula.Functions;
using GRC.Common;
using GRC.Inspection.Dtos;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;
using GRC.Analytics;
using Microsoft.AspNetCore.Mvc;
using GRC.Common.Dtos;
using Abp.MultiTenancy;
using Abp.Runtime.Session;
using GRC.EntityFrameworkCore.StoreProcedure;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.LookUps.Dtos;
using System.Globalization;
using Newtonsoft.Json;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Text;

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules)]
    public partial class InternalAuditSchedulesAppService : GRCAppServiceBase, IInternalAuditSchedulesAppService
    {
		private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
		private readonly IInternalAuditSchedulesExcelExporter _internalAuditSchedulesExcelExporter;
		private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
		private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
		private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
		private readonly IRepository<AutidTypeTranslate> _autidTypeTranslateRepository;
		private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
		private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
		private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
		private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IRepository<User, long> _userRepository;
		private readonly IRepository<UserRole, long> _userRoleRepository;
		private readonly IRepository<Role> _roleRepository;
		private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IBlobMethods _blobMethods;
        private readonly IRepository<ChecklistQuestion, int> _lookup_checklistQuestionRepository;
        private readonly IRepository<OrganizationProcess, int> _lookup_organizationProcessRepository;
        private readonly IRepository<Report> _reportRepository;
        private readonly IRepository<ChecklistMaster> _checklistMasterRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<ProjectFileWorkflow> _projectFileWorkflowRepository;

        public InternalAuditSchedulesAppService(IRepository<OrganizationProcess> organizationProcessRepository,IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository,IRepository<ChecklistQuestion> checklistQuestionRepository,IRepository<ChecklistSubClause> checklistSubClauseRepository,IRepository<ChecklistMaster> checklistMasterRepository,IRepository<Report> reportRepository,IRepository<OrganizationProcess, int> lookup_organizationProcessRepository,IRepository<ChecklistQuestion, int> lookup_checklistQuestionRepository,IBlobMethods blobMethods,IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository,IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository,IRepository<AuditFinding> auditFindingRepository,IRepository<AuditQuestion> auditQuestionRepository,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IRepository<User, long> userRepository, IStoreProcedureRepository storeProcedureRepository,IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository,IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<AutidTypeTranslate> autidTypeTranslateRepository, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IInternalAuditSchedulesExcelExporter internalAuditSchedulesExcelExporter, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<ProjectFile> projectFileRepository, IRepository<ProjectFileWorkflow> projectFileWorkflowRepository)
		{
            _projectFileRepository = projectFileRepository;
            _projectFileWorkflowRepository = projectFileWorkflowRepository;
            _organizationProcessRepository = organizationProcessRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _checklistMasterRepository = checklistMasterRepository;
            _lookup_organizationProcessRepository = lookup_organizationProcessRepository;
			_reportRepository = reportRepository;
            _lookup_checklistQuestionRepository = lookup_checklistQuestionRepository;
            _blobMethods = blobMethods;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _auditFindingRepository = auditFindingRepository;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
			_internalAuditSchedulesExcelExporter = internalAuditSchedulesExcelExporter;
			_internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
			_internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
			_ltAuditTypeRepository = ltAuditTypeRepository;
			_autidTypeTranslateRepository = autidTypeTranslateRepository;
			_organizationUnitRepository = organizationUnitRepository;
			_ltAuditCriteriaRepository = ltAuditCriteriaRepository;
			_internalAuditPlanRepository = internalAuditPlanRepository;
			_internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
			_storeProcedureRepository = storeProcedureRepository;
			_userRepository = userRepository;
			_userRoleRepository = userRoleRepository;
			_roleRepository = roleRepository;
			_auditQuestionRepository = auditQuestionRepository;

		}

		public async Task<PagedResultDto<GetInternalAuditScheduleForViewDto>> GetAll(GetAllInternalAuditSchedulesInput input)
         {
			return await GetAllOptimized(input);
		}

		public async Task<GetInternalAuditScheduleForViewDto> GetInternalAuditScheduleForView(int id)
         {
            var internalAuditSchedule = await _internalAuditScheduleRepository.GetAsync(id);

            var output = new GetInternalAuditScheduleForViewDto { InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(internalAuditSchedule) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Edit)]
		 public async Task<GetInternalAuditScheduleForEditOutput> GetInternalAuditScheduleForEdit(EntityDto input)
         {
            var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditScheduleForEditOutput {InternalAuditSchedule = ObjectMapper.Map<CreateOrEditInternalAuditScheduleDto>(internalAuditSchedule)};
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditInternalAuditScheduleDto input)
         {
            int id;

            if (input.Id == null)
            {
                id = await Create(input);
            }
            else
            {
                id = await Update(input);
            }

            return id;
        }
	//	public static string AuditTypeName(int id)
 //       {
	//		var AuditTypeList = new List<LTAuditType>
	//{
	//	new LTAuditType { Id = 1, AuditTypeName = "Internal Audit" },
	//	new LTAuditType { Id = 2, AuditTypeName = "Operational Audit" },
	//	new LTAuditType { Id = 3, AuditTypeName = "Financial Audit" },
	//	new LTAuditType { Id = 4, AuditTypeName = "Supply Chain Audit" },
	//	new LTAuditType { Id = 5, AuditTypeName = "Customer Audit" },
	//	new LTAuditType { Id = 6, AuditTypeName = "External Audit" },

	//};
	//		string AuditTypeName = AuditTypeList.Where(c => c.Id == id).Select(c => c.AuditTypeName).FirstOrDefault();
	//			return AuditTypeName;
	//	}

		[AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create)]
		 protected virtual async Task<int> Create(CreateOrEditInternalAuditScheduleDto input)
         {
            // Map to entity
            var internalAuditSchedule = ObjectMapper.Map<InternalAuditSchedule>(input);
            internalAuditSchedule.Status = 1;

            if (AbpSession.TenantId != null)
            {
                internalAuditSchedule.TenantId = (int?)AbpSession.TenantId;
            }

            // Parse TentativeDate and extract start date to Date field
            if (!string.IsNullOrEmpty(input.TentativeDate))
            {
                internalAuditSchedule.Date = ParseStartDateFromRange(input.TentativeDate);
            }

            // Insert and get ID
            int scheduleId = await _internalAuditScheduleRepository.InsertAndGetIdAsync(internalAuditSchedule);

            // Insert departments and criteria sequentially (not in parallel)
            // DbContext can only handle one operation at a time
            await InsertDepartmentsAsync(scheduleId, input.MemberedOrganizationUnits);
            await InsertAuditCriteriasAsync(scheduleId, input.MemberedAuditCriteria);

            return scheduleId;
        }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Edit)]
		 protected virtual async Task<int> Update(CreateOrEditInternalAuditScheduleDto input)
         {
            var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync((int)input.Id);

            if (internalAuditSchedule == null)
            {
                throw new Exception($"Audit Schedule with ID {input.Id} not found");
            }

            // Update ALL fields (not just one like the old version!)
            // This is the MAJOR FIX - old version only updated one field per request

            // Update basic fields

            if (!string.IsNullOrEmpty(input.AuditLocation))
                internalAuditSchedule.AuditLocation = input.AuditLocation;

            if (!string.IsNullOrEmpty(input.AuditPurpose))
                internalAuditSchedule.AuditPurpose = input.AuditPurpose;

            if (!string.IsNullOrEmpty(input.OrganizationName))
                internalAuditSchedule.OrganizationName = input.OrganizationName;

            if (!string.IsNullOrEmpty(input.CustomerName))
                internalAuditSchedule.CustomerName = input.CustomerName;

            if (!string.IsNullOrEmpty(input.SupplierName))
                internalAuditSchedule.SupplierName = input.SupplierName;

            if (!string.IsNullOrEmpty(input.Confidentiality))
                internalAuditSchedule.Confidentiality = input.Confidentiality;

            if (!string.IsNullOrEmpty(input.Objective))
                internalAuditSchedule.Objective = input.Objective;

            if (!string.IsNullOrEmpty(input.AuditSummary))
                internalAuditSchedule.AuditSummary = input.AuditSummary;

            if (!string.IsNullOrEmpty(input.Observation))
                internalAuditSchedule.Observation = input.Observation;

            if (!string.IsNullOrEmpty(input.CancelReason))
            {
                internalAuditSchedule.CancelReason = input.CancelReason;
                internalAuditSchedule.Status = 4; // Cancelled
            }

            // Update nullable int fields
            if (input.Procedure.HasValue)
                internalAuditSchedule.Procedure = input.Procedure;

            if (input.Control.HasValue)
                internalAuditSchedule.Control = input.Control;

            if (input.Metrics.HasValue)
                internalAuditSchedule.Metrics = input.Metrics;

            if (input.Improvement.HasValue)
                internalAuditSchedule.Improvement = input.Improvement;

            if (input.CustomerId.HasValue)
                internalAuditSchedule.CustomerId = input.CustomerId;

            if (input.SupplierId.HasValue)
                internalAuditSchedule.SupplierId = input.SupplierId;

            if (input.Date.HasValue)
                internalAuditSchedule.Date = input.Date.Value;

            if (!string.IsNullOrEmpty(input.TentativeDate))
            {
                internalAuditSchedule.TentativeDate = input.TentativeDate;
                // Parse and extract start date from TentativeDate range
                internalAuditSchedule.Date = ParseStartDateFromRange(input.TentativeDate);
            }

            if (input.AuditTypeId > 0)
                internalAuditSchedule.AuditTypeId = input.AuditTypeId;

            // Update status if provided
            if (input.Status.HasValue)
            {
                internalAuditSchedule.Status = input.Status;
            }

            // Update departments and criteria if provided
            if (input.MemberedOrganizationUnits != null && input.MemberedOrganizationUnits.Any())
            {
                await UpdateDepartmentsAsync(input.Id.Value, input.MemberedOrganizationUnits);
            }

            if (input.MemberedAuditCriteria != null && input.MemberedAuditCriteria.Any())
            {
                await UpdateAuditCriteriasAsync(input.Id.Value, input.MemberedAuditCriteria);
            }

            // Save changes
            await _internalAuditScheduleRepository.UpdateAsync(internalAuditSchedule);

            return input.Id.Value;

        }
        private DateTime ParseStartDateFromRange(string tentativeDateRange)
        {
            try
            {
                if (string.IsNullOrEmpty(tentativeDateRange))
                {
                    return DateTime.Now;
                }

                // Split by separator (including " to " used by Flatpickr range picker)
                var parts = tentativeDateRange.Split(new[] { " to ", " - ", " – ", "-", "–" }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length > 0)
                {
                    var startDateString = parts[0].Trim();

                    // Try parsing with DD/MM/YYYY format
                    if (DateTime.TryParseExact(startDateString, "dd/MM/yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime startDate))
                    {
                        return startDate;
                    }

                    // Fallback: Try general parse
                    if (DateTime.TryParse(startDateString, out DateTime fallbackDate))
                    {
                        return fallbackDate;
                    }
                }

                // If parsing fails, return current date
                return DateTime.Now;
            }
            catch
            {
                return DateTime.Now;
            }
        }


        /// <summary>
        /// Batch insert departments - OPTIMIZED
        /// </summary>
        private async Task InsertDepartmentsAsync(int scheduleId, List<long> departmentIds)
        {
            if (departmentIds == null || !departmentIds.Any())
                return;

            var departments = departmentIds.Select(deptId => new InternalAuditScheduleDepartments
            {
                InternalAuditScheduleId = scheduleId,
                OrganizationUnitId = deptId,
                TenantId = (int?)AbpSession.TenantId
            }).ToList();

            // Batch insert (single database call)
            foreach (var dept in departments)
            {
                await _internalAuditScheduleDepartmentsRepository.InsertAsync(dept);
            }
        }

        /// <summary>
        /// Batch insert audit criterias - OPTIMIZED
        /// </summary>
        private async Task InsertAuditCriteriasAsync(int scheduleId, List<int> criteriaIds)
        {
            if (criteriaIds == null || !criteriaIds.Any())
                return;

            var criterias = criteriaIds.Select(criteriaId => new InternalAuditScheduleAuditCriterias
            {
                InternalAuditScheduleId = scheduleId,
                LTAuditCriteriaId = criteriaId,
                TenantId = (int?)AbpSession.TenantId
            }).ToList();

            // Batch insert (single database call)
            foreach (var criteria in criterias)
            {
                await _internalAuditScheduleAuditCriteriasRepository.InsertAsync(criteria);
            }
        }



        /// <summary>
        /// Update departments - Delete old + Insert new - OPTIMIZED
        /// </summary>
        private async Task UpdateDepartmentsAsync(int scheduleId, List<long> newDepartmentIds)
        {
            // Get existing department IDs
            var existingDeptIds = await _internalAuditScheduleDepartmentsRepository.GetAll()
                .Where(d => d.InternalAuditScheduleId == scheduleId)
                .Select(d => d.OrganizationUnitId)
                .ToListAsync();

            // Find departments to add and remove
            var toAdd = newDepartmentIds.Except(existingDeptIds).ToList();
            var toRemove = existingDeptIds.Except(newDepartmentIds).ToList();

            // Remove departments (batch delete)
            if (toRemove.Any())
            {
                var deptsToDelete = await _internalAuditScheduleDepartmentsRepository.GetAll()
                    .Where(d => d.InternalAuditScheduleId == scheduleId && toRemove.Contains(d.OrganizationUnitId))
                    .ToListAsync();

                foreach (var dept in deptsToDelete)
                {
                    await _internalAuditScheduleDepartmentsRepository.DeleteAsync(dept);
                }
            }

            // Add new departments (batch insert)
            if (toAdd.Any())
            {
                await InsertDepartmentsAsync(scheduleId, toAdd);
            }
        }

        /// <summary>
        /// Update audit criterias - Delete old + Insert new - OPTIMIZED
        /// </summary>
        private async Task UpdateAuditCriteriasAsync(int scheduleId, List<int> newCriteriaIds)
        {
            // Get existing criteria IDs
            var existingCriteriaIds = await _internalAuditScheduleAuditCriteriasRepository.GetAll()
                .Where(c => c.InternalAuditScheduleId == scheduleId)
                .Select(c => c.LTAuditCriteriaId)
                .ToListAsync();

            // Find criterias to add and remove
            var toAdd = newCriteriaIds.Except(existingCriteriaIds).ToList();
            var toRemove = existingCriteriaIds.Except(newCriteriaIds).ToList();

            // Remove criterias (batch delete)
            if (toRemove.Any())
            {
                var criteriasToDelete = await _internalAuditScheduleAuditCriteriasRepository.GetAll()
                    .Where(c => c.InternalAuditScheduleId == scheduleId && toRemove.Contains(c.LTAuditCriteriaId))
                    .ToListAsync();

                foreach (var criteria in criteriasToDelete)
                {
                    await _internalAuditScheduleAuditCriteriasRepository.DeleteAsync(criteria);
                }
            }

            // Add new criterias (batch insert)
            if (toAdd.Any())
            {
                await InsertAuditCriteriasAsync(scheduleId, toAdd);
            }
        }
        public async Task<GetReportForViewDto> GetReport()
        {
            var report = await _reportRepository.FirstOrDefaultAsync(c => c.Title == "AuditReport");

            var output = new GetReportForViewDto { Report = ObjectMapper.Map<ReportDto>(report) };

            //if (output.Report.UserId != null)
            //{
            //    var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Report.UserId);
            //    output.UserName = _lookupUser?.Name?.ToString();
            //}

            return output;
        }
        public async Task<AuditReportTypeDataViewModel> GetAuditReport(int auditPlanId, int type)
        {
            var model = new AuditReportTypeDataViewModel();

            // Check if this is a JSON-based checklist first
            var planChecklist = await _internalAuditPlanChecklistRepository.GetAll()
                .FirstOrDefaultAsync(x => x.InternalAuditPlanId == auditPlanId);
            bool isJsonBased = planChecklist != null && !string.IsNullOrWhiteSpace(planChecklist.JsonData);

            var findingsTasks = new List<GetAuditFindingForViewDto>();
            int totalFindingCount = 0;
            int findingCount = 0;

            if (isJsonBased)
            {
                // JSON-based: Load findings from JSON
                findingsTasks = await BuildFindingsFromJson(planChecklist, type, auditPlanId);
                findingCount = findingsTasks.Count;
                totalFindingCount = findingCount;
            }
            else
            {
                // Database-based: Fetch audit findings data - simplified query
                var findingsData = await (from o in _auditFindingRepository.GetAll()
                                          where o.InternalAuditPlanId == auditPlanId
                                          join o1 in _lookup_checklistQuestionRepository.GetAll()
                                              on o.ChecklistQuestionId equals o1.Id into j1
                                          from s1 in j1.DefaultIfEmpty()
                                          join o2 in _lookup_organizationProcessRepository.GetAll()
                                              on o.OrganizationProcessId equals o2.Id into j2
                                          from s2 in j2.DefaultIfEmpty()
                                          join o3 in _organizationUnitRepository.GetAll()
                                              on o.OrganizationUnitId equals o3.Id into j3
                                          from s3 in j3.DefaultIfEmpty()
                                          join o4 in _ltAuditCriteriaRepository.GetAll()
                                              on o.Standard equals o4.Id into j4
                                          from s4 in j4.DefaultIfEmpty()
                                          select new
                                          {
                                              o,
                                              s1,
                                              s2,
                                              s3,
                                              s4
                                          }).ToListAsync();

                totalFindingCount = await _auditFindingRepository.GetAll().CountAsync();
                findingCount = findingsData.Count;

                // Process findings data
                foreach (var data in findingsData)
                {
                    var auditFinding = new GetAuditFindingForViewDto
                    {
                        AuditFinding = new AuditFindingDto
                        {
                            Standard = data.o.Standard,
                            Requirement = data.o.Requirement,
                            NCStatement = data.o.NCStatement,
                            Finding = data.o.Finding,
                            Evidence = data.o.Evidence,
                            FilePath = data.o.FilePath,
                            Classification = data.o.Classification,
                            InternalAuditPlanId = data.o.InternalAuditPlanId,
                            Id = data.o.Id
                        },
                        ChecklistQuestionQuestion = data.s1?.Question ?? "",
                        OrganizationProcessOrganizationProcessName = data.s2?.OrganizationProcessName ?? "",
                        OrganizationUnitDisplayName = data.s3?.DisplayName ?? "",
                        AuditCriteriaName = data.s4?.AuditCriteriaName ?? "",
                        MyFiles = await GetFilesInSubfolder("AuditPlan/" + data.o.InternalAuditPlanId + "/" + data.o.ChecklistQuestionId),
                        NonConfirmatyFindingCount = findingCount,
                        TotalFindingCount = totalFindingCount
                    };
                    findingsTasks.Add(auditFinding);
                }
            }

            // Get current language for audit type translation
            var currentLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            // Split the complex query into manageable parts
            // First, get the base schedule data
            var scheduleQuery = from o in _internalAuditScheduleRepository.GetAll()
                                join ia in _internalAuditPlanRepository.GetAll()
                                    on o.Id equals ia.InternalAuditScheduleId
                                where ia.Id == auditPlanId
                                select new
                                {
                                    Schedule = o,
                                    Plan = ia
                                };

            var scheduleData = await scheduleQuery.FirstOrDefaultAsync();

            if (scheduleData == null)
            {
                // Handle case where no schedule is found
                return model;
            }

            // Get audit type translation separately
            var auditTypeName = "";
            if (scheduleData.Schedule.AuditTypeId!=null)
            {
                var auditType = await _ltAuditTypeRepository.GetAll()
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(x => x.Id == scheduleData.Schedule.AuditTypeId);

                if (auditType != null)
                {
                    var translation = await _autidTypeTranslateRepository.GetAll()
                        .FirstOrDefaultAsync(x => x.CoreId == auditType.Id && x.Language == currentLanguage);

                    auditTypeName = translation?.AuditTypeName ?? auditType.DefaultAuditTypeName ?? "";
                }
            }

            // Get related data separately to avoid complex joins
            var departmentNames = await (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                         join o2 in _organizationUnitRepository.GetAll()
                                             on o1.OrganizationUnitId equals o2.Id
                                         where o1.InternalAuditScheduleId == scheduleData.Schedule.Id
                                         select o2.DisplayName).ToListAsync();

            var auditTeam = await (from o1 in _internalAuditPlanAuditTeamRepository.GetAll()
                                   join o2 in _userRepository.GetAll()
                                       on o1.AuditTeamId equals o2.Id
                                   where o1.InternalAuditPlanId == auditPlanId
                                   select o2).ToListAsync();

            var leadAuditor = await (from o1 in _internalAuditPlanAuditorRepository.GetAll()
                                     join o2 in _userRepository.GetAll()
                                         on o1.AuditorId equals o2.Id
                                     where o1.InternalAuditPlanId == auditPlanId
                                     select o2).ToListAsync();

            var auditCriteriaNames = await (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                            join o2 in _ltAuditCriteriaRepository.GetAll()
                                                on o1.LTAuditCriteriaId equals o2.Id
                                            where o1.InternalAuditScheduleId == scheduleData.Schedule.Id
                                            select o2.AuditCriteriaName).ToListAsync();

            // Create AuditReportViewModel
            var internalAuditSchedules = new List<AuditReportViewModel>
    {
        new AuditReportViewModel
        {
            InternalAuditSchedule = new InternalAuditScheduleDto
            {
                AuditType = auditTypeName,
                TenantId = scheduleData.Schedule.TenantId,
                UserId = AbpSession.UserId,
                AuditLocation = scheduleData.Schedule.AuditLocation,
                AuditPurpose = scheduleData.Schedule.AuditPurpose,
                CustomerId = scheduleData.Schedule.CustomerId,
                Date = scheduleData.Schedule.Date,
                OrganizationName = scheduleData.Schedule.OrganizationName,
                SupplierId = scheduleData.Schedule.SupplierId,
                Id = scheduleData.Schedule.Id,
                AuditTypeId = scheduleData.Schedule.AuditTypeId,
                Status = scheduleData.Schedule.Status,
                CancelReason = scheduleData.Schedule.CancelReason,
                Confidentiality = scheduleData.Schedule.Confidentiality,
                AuditSummary = scheduleData.Schedule.AuditSummary,
                Objective = scheduleData.Schedule.Objective,
                Observation = scheduleData.Schedule.Observation,
                AutoCode = scheduleData.Schedule.AutoCode,
                Control = scheduleData.Schedule.Control,
                Improvement = scheduleData.Schedule.Improvement,
                Metrics = scheduleData.Schedule.Metrics,
                Procedure = scheduleData.Schedule.Procedure,
            },
            InternalAuditPlan = ObjectMapper.Map<InternalAuditPlanDto>(scheduleData.Plan),
            AuditCriteria = string.Join(", ", auditCriteriaNames),
            OrganizationUnit = string.Join(", ", departmentNames),
            Auditor = ObjectMapper.Map<List<UserListDto>>(leadAuditor),
            AuditTeam = ObjectMapper.Map<List<UserListDto>>(auditTeam),
            TenantName = (await TenantManager.FindByIdAsync((int)AbpSession.TenantId))?.Name,
            Findings = findingsTasks,
            FindingCount1 = findingsTasks.Count(c => c.AuditFinding.Classification == 1),
            FindingCount2 = findingsTasks.Count(c => c.AuditFinding.Classification == 2),
            FindingCount3 = findingsTasks.Count(c => c.AuditFinding.Classification == 3),
            FindingCount4 = findingsTasks.Count(c => c.AuditFinding.Classification == 4)
        }
    };

            // Fetch and process data based on type
            // Try JSON-based approach first (newer), fallback to stored procedures (legacy)
            List<dynamic> data2 = new List<dynamic>();
            bool useJsonData = false;

            // Use already-checked planChecklist and isJsonBased from above
            if (isJsonBased)
            {
                try
                {
                    // JSON-based approach: Build report data from JSON using strongly-typed DTOs
                    data2 = await BuildAuditReportDataFromJson(planChecklist.JsonData, auditPlanId, type);
                    useJsonData = true;
                }
                catch
                {
                    // If JSON parsing fails, fall back to stored procedures below
                    useJsonData = false;
                }
            }

            // Fallback to stored procedures if JSON data doesn't exist or failed
            if (!useJsonData || data2.Count == 0)
            {
                var parameters = new SqlParameter[] { new SqlParameter("@PlanId", auditPlanId) };
                data2 = type == 1
                    ? await _storeProcedureRepository.GetStoreProcedureService("AuditReportByClause", parameters)
                    : await _storeProcedureRepository.GetStoreProcedureService("AuditReportByProcess", parameters);
            }

            var data26 = data2.GroupBy(c => new { c.Name, c.Id }).ToList();
            var data21 = new List<double?>();
            var data31 = new List<string>();

            foreach (var itm in data26)
            {
                int count = 0;
                int fcount = 0;
                data31.Add(itm.Key.Name);

                foreach (var itm1 in itm)
                {
                    if (itm1.finding == 1 || itm1.finding == 2)
                    {
                        count += itm1.Count;
                    }
                    if (itm1.finding == 1)
                    {
                        fcount += itm1.Count;
                    }
                }
                if (count > 0)
                {
                    data21.Add((fcount * 100) / (double)count);
                }
                else
                {
                    data21.Add(0);
                }
            }

            model.MainClauseDataList = data31
                .Select((clause, index) => new MainClauseData
                {
                    MainClause = clause,
                    MainClausePer = (int?)data21.ElementAtOrDefault(index)
                })
                .ToList();

            var total = data2.Count(c => c.finding == 1 || c.finding == 2);
            var f3 = data2.Count(c => c.finding == 1);
            var f3count = total > 0 ? (f3 * 100) / total : 0;
            model.TotalFindings = f3count;

            model.AuditReports = new List<AuditReportDto>();

            foreach (var itm2 in data26)
            {
                var ars = new AuditReportDto
                {
                    MasterTitle = itm2.Key.Name,
                    Id = itm2.Key.Id,
                    SubClasue = new List<SubClasueDto>()
                };

                var subdata = itm2.GroupBy(c => new { c.SubName, c.SubId }).ToList();

                foreach (var itm in subdata)
                {
                    int count = 0;
                    int f1count = 0;
                    int f2count = 0;
                    var qList = new List<PercentageDto>();

                    var s1 = new SubClasueDto
                    {
                        Description = itm.Key.SubName,
                        SId = itm.Key.SubId
                    };

                    foreach (var itm1 in itm)
                    {
                        PercentageDto q1;

                        if (useJsonData)
                        {
                            // JSON-based: QuestionId is int, QuestionGuid is string, Files from JSON
                            q1 = new PercentageDto
                            {
                                Question = itm1.Question,
                                Description = itm1.Description,
                                QuestionId = (int?)itm1.QuestionId,
                                QuestionGuid = (string)itm1.QuestionGuid,
                                CreatorUserId = itm1.QCreator,
                                AuditfindingId = itm1.auditfindingId ?? 0,
                                Compliant = itm1.finding ?? 0,
                                Files = itm1.Files as List<QuestionFileReportDto> ?? new List<QuestionFileReportDto>()
                            };
                        }
                        else
                        {
                            // Database-based: QuestionId comes from stored procedure, no QuestionGuid, no Files
                            q1 = new PercentageDto
                            {
                                Question = itm1.Question,
                                Description = itm1.Description,
                                QuestionId = (int?)itm1.QuestionId,
                                QuestionGuid = null,
                                CreatorUserId = itm1.QCreator,
                                AuditfindingId = itm1.auditfindingId ?? 0,
                                Compliant = itm1.finding ?? 0,
                                Files = new List<QuestionFileReportDto>()
                            };
                        }

                        if (itm1.finding == 1 || itm1.finding == 2)
                        {
                            count += itm1.Count;
                        }
                        if (itm1.finding == 1)
                        {
                            f1count += itm1.Count;
                        }
                        qList.Add(q1);
                        if (itm1.finding == 2)
                        {
                            f2count += itm1.Count;
                        }
                    }
                    s1.Question = new List<PercentageDto>(qList);
                    if (count != 0)
                    {
                        s1.CPercentage = (f1count * 100) / count;
                        s1.NPercentage = (f2count * 100) / count;
                        ars.SubClasue.Add(s1);
                    }
                }
                model.AuditReports.Add(ars);
            }

            // Assign internalAuditSchedules to the model
            model.InternalAuditSchedules = internalAuditSchedules;
            model.AuditFinding = findingsTasks;

            return model;
        }
        public AuditReportTypeDataViewModel GetAuditReportByType(int auditPlanId,int Type)
        {
            var data = (from acl in _internalAuditPlanChecklistRepository.GetAll()
                             join cm in _checklistMasterRepository.GetAll() on acl.ChecklistId equals cm.ChecklistDetailId
                             join cs in _checklistSubClauseRepository.GetAll() on cm.Id equals cs.ChecklistMasterId
                             join cq in _checklistQuestionRepository.GetAll() on cs.Id equals cq.ChecklistSubClauseId
                             join cqo in _checklistQuestionOrganizationProcessRepository.GetAll() on cq.Id equals cqo.ChecklistQuestionId
                             join op in _organizationProcessRepository.GetAll() on cqo.OrganizationProcessId equals op.Id
                             join aq in _auditFindingRepository.GetAll() on new  { Id1 = (int?)cq.Id, Id2 = (int?)acl.InternalAuditPlanId, Id3 = (int?)op.Id }
                             equals new  { Id1 = aq.ChecklistQuestionId, Id2 = aq.InternalAuditPlanId, Id3 = aq.OrganizationProcessId }
                        where acl.InternalAuditPlanId == auditPlanId
                             group new { op, cs, cq, aq } by new { op.OrganizationProcessName, op.Id, cs.SubClause, subId=cs.Id, cq.Question, CQId=cq.Id,AQId= aq.Id,Classification= aq.Classification, cq.CreatorUserId } into g
                             select new
                             {
                                 g.Key.OrganizationProcessName,
                                 g.Key.Id,
                                 g.Key.SubClause,
                                 SubId = g.Key.subId,
                                 g.Key.Question,
                                 QuestionId = g.Key.CQId,
                                 AuditFindingId = g.Key.AQId,
                                 Finding = g.Key.Classification,
                                 QCreator = g.Key.CreatorUserId,
                                 Count = g.Count(),
                                 TotalCount = g.Count(x => x.aq.Classification == 1 || x.aq.Classification == 2),
                                 Finding1Count = g.Count(x => x.aq.Classification == 1),
                                 Finding2Count = g.Count(x => x.aq.Classification == 2),
                                 Finding1Percentage = g.Count(x => x.aq.Classification == 1) * 100.0 / g.Count(x => x.aq.Classification == 1),
                                 Finding2Percentage = g.Count(x => x.aq.Classification == 2) * 100.0 / g.Count(x => x.aq.Classification == 2)
                             }).ToList();

            var model = new AuditReportTypeDataViewModel
            {
                MainClause = new List<string>(),
                MainClausePer = new List<double?>(),
                AuditReports = new List<AuditReportDto>()
            };

            // Group by Name and Id  
            var dataGrouped = data.GroupBy(c => new { c.OrganizationProcessName, c.Id }).ToList();

            // Calculate MainClause and MainClausePer  
            foreach (var itm in dataGrouped)
            {
                model.MainClause.Add(itm.Key.OrganizationProcessName);
                var total = itm.Sum(x => x.TotalCount);
                var f1total = itm.Sum(x => x.Finding1Count);
                model.MainClausePer.Add(total > 0 ? (f1total * 100.0) / total : 0);
            }

            // Calculate TotalFindings  
            var totalFindings = data.Count(c => c.Finding == 1 || c.Finding == 2);
            var finding1Count = data.Count(c => c.Finding == 1);
            model.TotalFindings = (int)((totalFindings > 0) ? (finding1Count * 100.0) / totalFindings : 0);

            // Construct AuditReports  
            foreach (var itm2 in dataGrouped)
            {
                var ars = new AuditReportDto
                {
                    MasterTitle = itm2.Key.OrganizationProcessName,
                    Id = itm2.Key.Id,
                    SubClasue = itm2.GroupBy(sub => new { sub.SubClause, sub.SubId })
                                   .Select(subGroup => new SubClasueDto
                                   {
                                       Description = subGroup.Key.SubClause,
                                       SId = subGroup.Key.SubId,
                                       CPercentage = (int)subGroup.First().Finding1Percentage,
                                       NPercentage = (int)subGroup.First().Finding2Percentage,
                                       Question = subGroup.Select(q => new PercentageDto
                                       {
                                           Question = q.Question,
                                           Description = q.Question,
                                           QuestionId = q.QuestionId,
                                           CreatorUserId = q.QCreator,
                                           AuditfindingId = q.AuditFindingId,
                                           Compliant = q.Finding ?? 0
                                       }).ToList()
                                   }).ToList()
                };
                model.AuditReports.Add(ars);
            }

            return model;
        }  
        




        public async Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blobs = await _blobMethods.GetFilesInSubfolder(directoryName);
            var model = new List<IncidentFileDto>();

            foreach (IListBlobItem blobItem in blobs)
            {
                CloudBlockBlob blob = (CloudBlockBlob)blobItem;
                await blob.FetchAttributesAsync();
                var obj = new IncidentFileDto();

                obj.URL = blob.Uri.ToString();
                obj.FileName = Path.GetFileNameWithoutExtension(blob.Name);
                obj.FileExtension = Path.GetExtension(blob.Name);
                model.Add(obj);

            }

            return model;
        }

        [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Delete)]
         public async Task Delete(EntityDto input)
         {
			var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync((int)input.Id);
		//	internalAuditSchedule.Status = 4;
		//	ObjectMapper.Map(input, internalAuditSchedule);
			await _internalAuditScheduleRepository.DeleteAsync(input.Id);
         }

        /// <summary>
        /// Archive an internal audit schedule
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Edit)]
        public async Task ArchiveAudit(EntityDto input)
        {
            var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.Id);
            if (internalAuditSchedule != null)
            {
                internalAuditSchedule.IsArchive = true;
                await _internalAuditScheduleRepository.UpdateAsync(internalAuditSchedule);
            }
        }

        /// <summary>
        /// Unarchive an internal audit schedule
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Edit)]
        public async Task UnarchiveAudit(EntityDto input)
        {
            var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.Id);
            if (internalAuditSchedule != null)
            {
                internalAuditSchedule.IsArchive = false;
                await _internalAuditScheduleRepository.UpdateAsync(internalAuditSchedule);
            }
        }

		public async Task<FileDto> GetInternalAuditSchedulesToExcel(GetAllInternalAuditSchedulesForExcelInput input)
         {
			
			var filteredInternalAuditSchedules = _internalAuditScheduleRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AuditLocation.Contains(input.Filter) || e.AuditPurpose.Contains(input.Filter) || e.OrganizationName.Contains(input.Filter))
						.WhereIf(input.MinAuditTypeIdFilter != null, e => e.AuditTypeId >= input.MinAuditTypeIdFilter)
						.WhereIf(input.MaxAuditTypeIdFilter != null, e => e.AuditTypeId <= input.MaxAuditTypeIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditLocationFilter),  e => e.AuditLocation == input.AuditLocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditPurposeFilter),  e => e.AuditPurpose == input.AuditPurposeFilter)
						.WhereIf(input.MinCustomerIdFilter != null, e => e.CustomerId >= input.MinCustomerIdFilter)
						.WhereIf(input.MaxCustomerIdFilter != null, e => e.CustomerId <= input.MaxCustomerIdFilter)
						.WhereIf(input.MinDateFilter != null, e => e.Date >= input.MinDateFilter)
						.WhereIf(input.MaxDateFilter != null, e => e.Date <= input.MaxDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationNameFilter),  e => e.OrganizationName == input.OrganizationNameFilter)
						.WhereIf(input.MinSupplierIdFilter != null, e => e.SupplierId >= input.MinSupplierIdFilter)
						.WhereIf(input.MaxSupplierIdFilter != null, e => e.SupplierId <= input.MaxSupplierIdFilter);

			var query = (from o in filteredInternalAuditSchedules
                         select new GetInternalAuditScheduleForViewDto() { 
							InternalAuditSchedule = new InternalAuditScheduleDto
							{
                                AuditTypeId = o.AuditTypeId,
                                AuditLocation = o.AuditLocation,
                                AuditPurpose = o.AuditPurpose,
                                CustomerId = o.CustomerId,
                                Date = o.Date,
                                OrganizationName = o.OrganizationName,
                                SupplierId = o.SupplierId,
                                Id = o.Id
							}
						 });


            var internalAuditScheduleListDtos = await query.ToListAsync();

            return _internalAuditSchedulesExcelExporter.ExportToFile(internalAuditScheduleListDtos);
         }

   //     public static async Task<dynamic> GetByAuditFor(int? planId)
   //     {
			
			//return test.GetByAudit(planId);

   //     }

        public async Task<dynamic> GetByAudit(int? planId)
		{
            int compliantCount = 0;
            int nonCompliantCount = 0;
            // Check if this is a JSON-based checklist
            var checklist = await _internalAuditPlanChecklistRepository.GetAll()
				.FirstOrDefaultAsync(c => c.InternalAuditPlanId == planId);

			bool isJsonBased = checklist != null && !string.IsNullOrWhiteSpace(checklist.JsonData);

            if (isJsonBased)
            {
                // Calculate compliance from JSON data
                return await GetComplianceFromJson(checklist);
            }
            else
            {
                // Convert dynamic to List<object> with anonymous types
                var result = new List<object>();
                // Use stored procedure for database-based checklists
                var parameters = new SqlParameter[] {
                    new  SqlParameter("@PlanId", planId),
                    new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
                };

                var spData = await _storeProcedureRepository.GetStoreProcedureService("ByAudit", parameters);
                if (spData != null && spData.Any())
                {
                   

                    foreach (var item in spData)
                    {
                        result.Add(new
                        {
                            Finding = item.Finding?.ToString() ?? string.Empty,
                            Percentage = Convert.ToDecimal(item.Percentage ?? 0),
                            Count=0
                        });
                    }

                }
                return result;

            }
        }

        private async Task<List<object>> GetComplianceFromJson(InternalAuditPlanChecklist checklist)
        {
            int compliantCount = 0;
            int nonCompliantCount = 0;
            int totalCount = 0;

            try
            {
                // Determine checklist type (1 = Clause-based, 2 = Process-based)
                if (checklist.Type == 1)
                {
                    // Clause-based checklist
                    var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                    if (masters != null)
                    {
                        foreach (var master in masters)
                        {
                            if (master.Clauses != null)
                            {
                                foreach (var subClause in master.Clauses)
                                {
                                    if (subClause.Questions != null)
                                    {
                                        foreach (var question in subClause.Questions)
                                        {
                                            // Only count answered questions (FindingId 1 or 2)
                                            if (question.FindingId.HasValue)
                                            {
                                                if (question.FindingId == 1) // Compliant
                                                {
                                                    compliantCount++;
                                                    totalCount++;
                                                }
                                                else if (question.FindingId == 2) // Non-Compliant
                                                {
                                                    nonCompliantCount++;
                                                    totalCount++;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else if (checklist.Type == 2)
                {
                    // Process-based checklist
                    var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                    if (departments != null)
                    {
                        foreach (var dept in departments)
                        {
                            if (dept.Processes != null)
                            {
                                foreach (var process in dept.Processes)
                                {
                                    if (process.Questions != null)
                                    {
                                        foreach (var question in process.Questions)
                                        {
                                            // Only count answered questions (FindingId 1 or 2)
                                            if (question.FindingId.HasValue)
                                            {
                                                if (question.FindingId == 1) // Compliant
                                                {
                                                    compliantCount++;
                                                    totalCount++;
                                                }
                                                else if (question.FindingId == 2) // Non-Compliant
                                                {
                                                    nonCompliantCount++;
                                                    totalCount++;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Return empty result if JSON parsing fails
                return new List<object>();
            }

            // Calculate percentages - use decimal for more precision
            decimal compliantPercentage = totalCount > 0 ?
                Math.Round((decimal)compliantCount * 100 / totalCount, 2) : 0;
            decimal nonCompliantPercentage = totalCount > 0 ?
                Math.Round((decimal)nonCompliantCount * 100 / totalCount, 2) : 0;

            // Return data using anonymous types
            var result = new List<object>
    {
        new
        {
            Finding = "Compliant",
            Percentage = compliantPercentage,
            Count = compliantCount
        },
        new
        {
            Finding = "Non-Compliant",
            Percentage = nonCompliantPercentage,
            Count = nonCompliantCount
        }
    };

            return result;
        }
        public async Task<dynamic> GetByClause(int? planId)
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@PlanId", planId),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByClause", parameters);

			return data;

		}
		public async Task<dynamic> GetByOrganizationProcess(int? planId)
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@PlanId", planId),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByOrganizationProcess", parameters);

			return data;

		}
		public async Task<dynamic> AuditChartYTD()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("AuditChartYTD", parameters);

			return data;

		}
		public async Task<dynamic> AuditCount()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("AuditCount", parameters);

			return data;

		}
		public async Task<dynamic> AuditCountByStatus()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("AuditCountByStatus", parameters);

			return data;

		}
		public async Task<dynamic> AuditByDepartmentChart()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("AuditByDepartmentChart", parameters);

			return data;

		}
		public async Task<dynamic> ByAuditFindingClassification()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByAuditFindingClassification", parameters);

			return data;

		}
		public async Task<dynamic> ByAuditFindingClassificationChart()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByAuditFindingClassificationChart", parameters);

			return data;

		}
        public async Task<GetReportForViewDto> GetTestReport()
        {
            var report = await _reportRepository.FirstOrDefaultAsync(c => c.Title == "TestReport");

            var output = new GetReportForViewDto { Report = ObjectMapper.Map<ReportDto>(report) };

            return output;
        }
        public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
        {
            var parameters = new SqlParameter[] {
            new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);


            var selectListGroups = data
            .Where(c => c.ParentId == null)
            .Select(i => new
            {
                Code = i.Code,
                Group = new SelectListGroup { Name = i.DisplayName }
            })
            .ToDictionary(x => x.Code, x => x.Group);

            // Create the SelectListItems with appropriate groups  
            var selectListItems = data
            .Where(user => user.ParentId != null) // Exclude parent items from the dropdown  
            .Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user.DisplayName,
                Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            })
            .ToList();
            //var selectListItems = data
            //    .Where(user => user.ParentId != null || data.Any(child => child.ParentId == user.Id))
            //    .Select(user => new SelectListItem
            //    {
            //        Value = user.Id.ToString(),
            //        Text = user.DisplayName,
            //        Group = user.ParentId == null ? null : selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            //    })
            //    .ToList();

            return selectListItems;
        }
        public async Task<IEnumerable<Employee>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = true,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = true,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }

            }
            return result;

        }
        public async Task<AuditReportTypeDataViewModel> GetInternalAuditScheduleForViewDateWise(DateTime? fdate, DateTime? todate, long? departmentIds, int? auditCriteriaIds)
        {
            //var internalAuditSchedule = await _internalAuditScheduleRepository.GetAll().Where(x=>x.Date>=fdate && x.Date<=todate).ToListAsync();

            //var output = new GetInternalAuditScheduleForViewDto { InternalAuditSchedule = ObjectMapper.Map<InternalAuditScheduleDto>(internalAuditSchedule) };

            //return output;
            var model = new AuditReportTypeDataViewModel();

            if (fdate!=null && todate!=null)
            {
               // Get current language for audit type translation
               var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

               var  internalAuditSchedulesQuery = from o in _internalAuditScheduleRepository.GetAll()
                                                  join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                                                  from ia in ps1.DefaultIfEmpty()
                                                  join auditType in _ltAuditTypeRepository.GetAll().IgnoreQueryFilters() on o.AuditTypeId equals auditType.Id into at
                                                  from auditType in at.DefaultIfEmpty()
                                                  join translation in _autidTypeTranslateRepository.GetAll() on auditType.Id equals translation.CoreId into tr
                                                  from translation in tr.Where(t => t.Language == currentLanguage).DefaultIfEmpty()
                                                  where o.Date >= fdate && o.Date <= todate && o.Status == 6
                                                  select new
                                                  {
                                                      o,
                                                      AuditTypeName = translation != null ? translation.AuditTypeName : (auditType != null ? auditType.DefaultAuditTypeName : ""),
                                                      InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia),
                                                      DepartmentName = (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                                        join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                                                        where o1.InternalAuditScheduleId == o.Id
                                                                        select o2.DisplayName).ToList(),

                                                      AuditCriteriaName = (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                                           join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                                                           where o1.InternalAuditScheduleId == o.Id
                                                                           select o2.AuditCriteriaName).ToList()

                                                  };
                var internalAuditSchedulesData = await internalAuditSchedulesQuery.ToListAsync();
                var internalAuditSchedules = internalAuditSchedulesData.Select(data => new AuditReportViewModel
                {
                    InternalAuditSchedule = new InternalAuditScheduleDto
                    {
                        AuditType = data.AuditTypeName,
                        TenantId = data.o.TenantId,
                        AuditLocation = data.o.AuditLocation,
                        AuditPurpose = data.o.AuditPurpose,
                        CustomerId = data.o.CustomerId,
                        Date = data.o.Date,
                        OrganizationName = data.o.OrganizationName,
                        SupplierId = data.o.SupplierId,
                        Id = data.o.Id,
                        AuditTypeId = data.o.AuditTypeId,
                        Status = data.o.Status,
                        CancelReason = data.o.CancelReason,
                        Confidentiality = data.o.Confidentiality,
                        AuditSummary = data.o.AuditSummary,
                        Objective = data.o.Objective,
                        Observation = data.o.Observation,
                        AutoCode = data.o.AutoCode,
                        Control = data.o.Control,
                        Improvement = data.o.Improvement,
                        Metrics = data.o.Metrics,
                        Procedure = data.o.Procedure,

                    },
                    InternalAuditPlan = data.InternalAuditPlans,
                    AuditCriteria = string.Join(", ", data.AuditCriteriaName),
                    OrganizationUnit = string.Join(", ", data.DepartmentName),
                    TenantName = TenantManager.FindById((int)AbpSession.TenantId).Name,

                }).ToList();
                model.InternalAuditSchedules = internalAuditSchedules;
            }
            if (departmentIds != null)
            {
                // Get current language for audit type translation
                var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                var internalAuditSchedulesQuery = from o in _internalAuditScheduleRepository.GetAll()
                                                  join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                                                  from ia in ps1.DefaultIfEmpty()
                                                  join auditType in _ltAuditTypeRepository.GetAll().IgnoreQueryFilters() on o.AuditTypeId equals auditType.Id into at
                                                  from auditType in at.DefaultIfEmpty()
                                                  join translation in _autidTypeTranslateRepository.GetAll() on auditType.Id equals translation.CoreId into tr
                                                  from translation in tr.Where(t => t.Language == currentLanguage).DefaultIfEmpty()
                                                  where o.Status == 6 && _internalAuditScheduleDepartmentsRepository.GetAll().Any(d => d.InternalAuditScheduleId == o.Id && d.OrganizationUnitId == departmentIds)
                                                  select new
                                                  {
                                                      o,
                                                      AuditTypeName = translation != null ? translation.AuditTypeName : (auditType != null ? auditType.DefaultAuditTypeName : ""),
                                                      InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia),
                                                      DepartmentName = (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                                        join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                                                        where o1.InternalAuditScheduleId == o.Id
                                                                        select o2.DisplayName).ToList(),

                                                      AuditCriteriaName = (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                                           join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                                                           where o1.InternalAuditScheduleId == o.Id
                                                                           select o2.AuditCriteriaName).ToList()

                                                  };
                var internalAuditSchedulesData = await internalAuditSchedulesQuery.ToListAsync();
                var internalAuditSchedules = internalAuditSchedulesData.Select(data => new AuditReportViewModel
                {
                    InternalAuditSchedule = new InternalAuditScheduleDto
                    {
                        AuditType = data.AuditTypeName,
                        TenantId = data.o.TenantId,
                        AuditLocation = data.o.AuditLocation,
                        AuditPurpose = data.o.AuditPurpose,
                        CustomerId = data.o.CustomerId,
                        Date = data.o.Date,
                        OrganizationName = data.o.OrganizationName,
                        SupplierId = data.o.SupplierId,
                        Id = data.o.Id,
                        AuditTypeId = data.o.AuditTypeId,
                        Status = data.o.Status,
                        CancelReason = data.o.CancelReason,
                        Confidentiality = data.o.Confidentiality,
                        AuditSummary = data.o.AuditSummary,
                        Objective = data.o.Objective,
                        Observation = data.o.Observation,
                        AutoCode = data.o.AutoCode,
                        Control = data.o.Control,
                        Improvement = data.o.Improvement,
                        Metrics = data.o.Metrics,
                        Procedure = data.o.Procedure,

                    },
                    InternalAuditPlan = data.InternalAuditPlans,
                    AuditCriteria = string.Join(", ", data.AuditCriteriaName),
                    OrganizationUnit = string.Join(", ", data.DepartmentName),
                    TenantName = TenantManager.FindById((int)AbpSession.TenantId).Name,

                }).ToList();
                model.InternalAuditSchedules = internalAuditSchedules;
            }
            if (auditCriteriaIds != null)
            {
                // Get current language for audit type translation
                var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                var internalAuditSchedulesQuery = from o in _internalAuditScheduleRepository.GetAll()
                                                  join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                                                  from ia in ps1.DefaultIfEmpty()
                                                  join auditType in _ltAuditTypeRepository.GetAll().IgnoreQueryFilters() on o.AuditTypeId equals auditType.Id into at
                                                  from auditType in at.DefaultIfEmpty()
                                                  join translation in _autidTypeTranslateRepository.GetAll() on auditType.Id equals translation.CoreId into tr
                                                  from translation in tr.Where(t => t.Language == currentLanguage).DefaultIfEmpty()
                                                  where o.Status == 6 && _internalAuditScheduleAuditCriteriasRepository.GetAll().Any(d => d.InternalAuditScheduleId == o.Id && d.LTAuditCriteriaId == auditCriteriaIds)
                                                  select new
                                                  {
                                                      o,
                                                      AuditTypeName = translation != null ? translation.AuditTypeName : (auditType != null ? auditType.DefaultAuditTypeName : ""),
                                                      InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia),
                                                      DepartmentName = (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                                        join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                                                        where o1.InternalAuditScheduleId == o.Id
                                                                        select o2.DisplayName).ToList(),

                                                      AuditCriteriaName = (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                                           join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                                                           where o1.InternalAuditScheduleId == o.Id
                                                                           select o2.AuditCriteriaName).ToList()

                                                  };
                var internalAuditSchedulesData = await internalAuditSchedulesQuery.ToListAsync();
                var internalAuditSchedules = internalAuditSchedulesData.Select(data => new AuditReportViewModel
                {
                    InternalAuditSchedule = new InternalAuditScheduleDto
                    {
                        AuditType = data.AuditTypeName,
                        TenantId = data.o.TenantId,
                        AuditLocation = data.o.AuditLocation,
                        AuditPurpose = data.o.AuditPurpose,
                        CustomerId = data.o.CustomerId,
                        Date = data.o.Date,
                        OrganizationName = data.o.OrganizationName,
                        SupplierId = data.o.SupplierId,
                        Id = data.o.Id,
                        AuditTypeId = data.o.AuditTypeId,
                        Status = data.o.Status,
                        CancelReason = data.o.CancelReason,
                        Confidentiality = data.o.Confidentiality,
                        AuditSummary = data.o.AuditSummary,
                        Objective = data.o.Objective,
                        Observation = data.o.Observation,
                        AutoCode = data.o.AutoCode,
                        Control = data.o.Control,
                        Improvement = data.o.Improvement,
                        Metrics = data.o.Metrics,
                        Procedure = data.o.Procedure,

                    },
                    InternalAuditPlan = data.InternalAuditPlans,
                    AuditCriteria = string.Join(", ", data.AuditCriteriaName),
                    OrganizationUnit = string.Join(", ", data.DepartmentName),
                    TenantName = TenantManager.FindById((int)AbpSession.TenantId).Name,

                }).ToList();
                model.InternalAuditSchedules = internalAuditSchedules;
            }
            return model;

        }

        /// <summary>
        /// Check if user is Auditor or Management Representative
        /// </summary>
        public async Task<bool> IsUserAuditorOrMR(long userId)
        {
            var auditorRole = await (from u in _userRepository.GetAll()
                                     join ur in _userRoleRepository.GetAll() on u.Id equals ur.UserId
                                     join r in _roleRepository.GetAll() on ur.RoleId equals r.Id
                                     where (r.Name == StaticRoleNames.Tenants.Auditor || r.Name == StaticRoleNames.Tenants.ManagementRepresentative)
                                           && u.Id == userId
                                     select u).FirstOrDefaultAsync();

            return auditorRole != null;
        }

        /// <summary>
        /// Get audit criterias by audit type
        /// </summary>
        public async Task<List<LTAuditCriteriaLTAuditTypeLookupTableDto>> GetAuditCriteriasByType(int auditTypeId)
        {
            return await (from o in _ltAuditCriteriaRepository.GetAll()
                          where o.LTAuditTypeId == auditTypeId
                          select new LTAuditCriteriaLTAuditTypeLookupTableDto
                          {
                              Id = o.Id,
                              DisplayName = o.AuditCriteriaName
                          }).ToListAsync();
        }

        /// <summary>
        /// Get membered audit criterias for schedule
        /// </summary>
        public async Task<List<int>> GetMemberedAuditCriteria(int scheduleId)
        {
            return await (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                          where o.InternalAuditScheduleId == scheduleId
                          select o.LTAuditCriteriaId).ToListAsync();
        }

        /// <summary>
        /// Get membered organization units for schedule
        /// </summary>
        public async Task<List<long>> GetMemberedOrganizationUnits(int scheduleId)
        {
            return await (from o in _internalAuditScheduleDepartmentsRepository.GetAll()
                          where o.InternalAuditScheduleId == scheduleId
                          select o.OrganizationUnitId).ToListAsync();
        }

        /// <summary>
        /// Get audit report filter data (criteria and departments)
        /// </summary>
        public async Task<AuditReportFilterDataDto> GetAuditReportFilterData()
        {
            var auditCriteria = await _ltAuditCriteriaRepository.GetAll()
                .Select(x => new AuditCriteriaDto
                {
                    Id = x.Id,
                    AuditCriteriaName = x.AuditCriteriaName
                }).ToListAsync();

            var departments = await _organizationUnitRepository.GetAll()
                .Select(x => new Dtos.DepartmentDto
                {
                    Id = x.Id,
                    DisplayName = x.DisplayName
                }).ToListAsync();

            return new AuditReportFilterDataDto
            {
                AuditCriteria = auditCriteria,
                Department = departments
            };
        }

        #region NEW METHODS FOR AUDIT SCHEDULE ENHANCEMENTS

        /// <summary>
        /// Get all audit types from LTAuditType table (Host-level only - shared across all tenants)
        /// </summary>
        public async Task<List<LTAuditTypeDto>> GetAllAuditTypes()
        {
            // Get current language
            var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            // LTAuditType is tenant-specific, INNER JOIN with translations to only show audit types with translation in current language
            var queryResult = await (from auditType in _ltAuditTypeRepository.GetAll()
                        join translation in _autidTypeTranslateRepository.GetAll()
                            on auditType.Id equals translation.CoreId
                        where translation.Language == currentLanguage
                        orderby auditType.Id
                        select new LTAuditTypeDto
                        {
                            Id = auditType.Id,
                            DefaultAuditTypeName = translation.AuditTypeName
                        }).ToListAsync();

            // Group by Id to avoid duplicates
            var result = queryResult
                .GroupBy(x => x.Id)
                .Select(g => g.First())
                .ToList();

            return result;
        }

        /// <summary>
        /// Get all data needed for CreateOrEdit view (replaces controller repository calls)
        /// </summary>
        public async Task<AuditScheduleViewModelDataDto> GetAuditScheduleViewModelData(int? id)
        {
            GetInternalAuditScheduleForEditOutput auditSchedule;
            List<long> selectedDepartments = null;
            List<int> selectedCriteria = null;
            int auditTypeId = 1; // Default to first audit type

            // Load audit schedule if editing
            if (id.HasValue)
            {
                auditSchedule = await GetInternalAuditScheduleForEdit(new EntityDto { Id = id.Value });
                auditTypeId = auditSchedule.InternalAuditSchedule.AuditTypeId;

                // Execute the repository calls sequentially to avoid concurrent DbContext usage
                selectedDepartments = await GetMemberedOrganizationUnits(id.Value);
                selectedCriteria = await GetMemberedAuditCriteria(id.Value);
            }
            else
            {
                // Create mode
                auditSchedule = new GetInternalAuditScheduleForEditOutput
                {
                    InternalAuditSchedule = new CreateOrEditInternalAuditScheduleDto
                    {
                        Date = DateTime.Now,
                        AuditTypeId = auditTypeId
                    }
                };
            }

            // Load departments hierarchy
            var departments = await PrepareDepartmentHierarchyData();

            // Load audit criteria with audit type names
            var auditCriteria = await PrepareAuditCriteriaData();

            // Load audit types
            var auditTypes = await GetAllAuditTypes();

            return new AuditScheduleViewModelDataDto
            {
                InternalAuditSchedule = auditSchedule.InternalAuditSchedule,
                AuditTypeId = auditTypeId,
                AuditTypes = auditTypes,
                Departments = departments,
                AuditCriteria = auditCriteria,
                SelectedDepartments = selectedDepartments ?? new List<long>(),
                SelectedCriteria = selectedCriteria ?? new List<int>()
            };
        }

        /// <summary>
        /// Prepare department hierarchy data for dual listbox
        /// </summary>
        private async Task<List<DepartmentHierarchyDto>> PrepareDepartmentHierarchyData()
        {
            var allDepartments = await _organizationUnitRepository.GetAll()
                .Select(orgUnit => new
                {
                    orgUnit.Id,
                    orgUnit.ParentId,
                    orgUnit.DisplayName
                })
                .ToListAsync();

            // Create lookup for HasChildren check
            var parentIds = new HashSet<long?>(allDepartments.Select(x => x.ParentId));

            var departmentData = allDepartments
                .Select(item => new DepartmentHierarchyDto
                {
                    Id = item.Id.ToString(),
                    ParentId = item.ParentId?.ToString(),
                    DepartmentId = item.Id,
                    DisplayName = item.DisplayName,
                    HasChildren = parentIds.Contains(item.Id),
                    Expanded = true,
                    Selectable = item.ParentId != null // Only departments selectable, not top-level companies
                })
                .ToList();

            return departmentData;
        }

        /// <summary>
        /// Prepare audit criteria data grouped by audit type
        /// </summary>
        private async Task<List<AuditCriteriaItemDto>> PrepareAuditCriteriaData()
        {
            // Get current language
            var currentLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            // Load audit types with translations using INNER JOIN to only show audit types with translation in current language
            var auditTypesQuery = await (from auditType in _ltAuditTypeRepository.GetAll()
                                    join translation in _autidTypeTranslateRepository.GetAll()
                                        on auditType.Id equals translation.CoreId
                                    where translation.Language == currentLanguage
                                    select new { auditType.Id, AuditTypeName = translation.AuditTypeName })
                                   .ToListAsync();

            // Group by Id to avoid duplicate keys (in case multiple translations exist)
            var auditTypes = auditTypesQuery
                .GroupBy(x => x.Id)
                .ToDictionary(g => g.Key, g => g.First().AuditTypeName);

            // Load criteria with audit type names
            var criteriaData = await _ltAuditCriteriaRepository.GetAll()
                .Select(criteria => new AuditCriteriaItemDto
                {
                    Id = criteria.Id,
                    DisplayName = criteria.AuditCriteriaName,
                    AuditTypeId = criteria.LTAuditTypeId,
                    AuditTypeName = auditTypes.ContainsKey(criteria.LTAuditTypeId)
                        ? auditTypes[criteria.LTAuditTypeId]
                        : "Unknown"
                })
                .ToListAsync();

            return criteriaData;
        }

        /// <summary>
        /// Create multiple audit schedules from a template with different tentative dates
        /// Copies ALL fields except Id, AutoCode, and TentativeDate
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create)]
        public async Task<List<CreateOrEditInternalAuditScheduleDto>> CreateMultipleFromTemplate(CreateMultipleAuditsInput input)
        {
            // Validate source audit exists
            var sourceAudit = await _internalAuditScheduleRepository
                .FirstOrDefaultAsync(x => x.Id == input.SourceAuditId);

            if (sourceAudit == null)
            {
                throw new Abp.UI.UserFriendlyException(L("SourceAuditNotFound"));
            }

            if (input.TentativeDates == null || !input.TentativeDates.Any())
            {
                throw new Abp.UI.UserFriendlyException(L("AtLeastOneDateRangeRequired"));
            }

            // Query junction tables separately to get department and criteria IDs
            var departmentIds = await _internalAuditScheduleDepartmentsRepository.GetAll()
                .Where(d => d.InternalAuditScheduleId == input.SourceAuditId)
                .Select(d => d.OrganizationUnitId)
                .ToListAsync();

            var criteriaIds = await _internalAuditScheduleAuditCriteriasRepository.GetAll()
                .Where(c => c.InternalAuditScheduleId == input.SourceAuditId)
                .Select(c => c.LTAuditCriteriaId)
                .ToListAsync();

            var createdAudits = new List<CreateOrEditInternalAuditScheduleDto>();

            // Create multiple audits
            foreach (var dateRange in input.TentativeDates)
            {
                // Map source audit to new DTO - COPY ALL FIELDS
                var newAudit = new CreateOrEditInternalAuditScheduleDto
                {
                    // Primary fields
                    AuditTypeId = sourceAudit.AuditTypeId,
                    TentativeDate = dateRange, // NEW DATE

                    // Location and purpose
                //    AuditLocation = sourceAudit.AuditLocation,
                    AuditPurpose = sourceAudit.AuditPurpose,
                  //  Objective = sourceAudit.Objective,

                    // Customer/Supplier info
                 //   CustomerId = sourceAudit.CustomerId,
                 //   CustomerName = sourceAudit.CustomerName,
                 //   SupplierId = sourceAudit.SupplierId,
                 //   SupplierName = sourceAudit.SupplierName,
                 //   OrganizationName = sourceAudit.OrganizationName,

                    // Additional details
                  //  AuditSummary = sourceAudit.AuditSummary,
                   // Confidentiality = sourceAudit.Confidentiality,
                   // Observation = sourceAudit.Observation,

                    // Metrics
                 //   Procedure = sourceAudit.Procedure,
                 //   Control = sourceAudit.Control,
                 //   Metrics = sourceAudit.Metrics,
                 //   Improvement = sourceAudit.Improvement,

                    // Copy relationships (from separate queries)
                    MemberedOrganizationUnits = departmentIds,
                    MemberedAuditCriteria = criteriaIds
                };

                // Create the audit (AutoCode will be auto-generated)
                await CreateOrEdit(newAudit);
                createdAudits.Add(newAudit);
            }

            return createdAudits;
        }

        /// <summary>
        /// Get template data for the "Create Multiple Audits" modal
        /// </summary>
        public async Task<AuditTemplateDataDto> GetAuditTemplateData(EntityDto input)
        {
            var sourceAudit = await _internalAuditScheduleRepository
                .FirstOrDefaultAsync(x => x.Id == input.Id);

            if (sourceAudit == null)
            {
                throw new Abp.UI.UserFriendlyException(L("SourceAuditNotFound"));
            }

            // Get audit type name
            var auditType = await _ltAuditTypeRepository.FirstOrDefaultAsync(sourceAudit.AuditTypeId);

            // Get department IDs and names
            var departmentIds = await _internalAuditScheduleDepartmentsRepository.GetAll()
                .Where(d => d.InternalAuditScheduleId == input.Id)
                .Select(d => d.OrganizationUnitId)
                .ToListAsync();

            var departmentNames = await _organizationUnitRepository.GetAll()
                .Where(ou => departmentIds.Contains(ou.Id))
                .Select(ou => ou.DisplayName)
                .ToListAsync();

            // Get criteria IDs and names
            var criteriaIds = await _internalAuditScheduleAuditCriteriasRepository.GetAll()
                .Where(c => c.InternalAuditScheduleId == input.Id)
                .Select(c => c.LTAuditCriteriaId)
                .ToListAsync();

            var criteriaNames = await _ltAuditCriteriaRepository.GetAll()
                .Where(ac => criteriaIds.Contains(ac.Id))
                .Select(ac => ac.AuditCriteriaName)
                .ToListAsync();

            return new AuditTemplateDataDto
            {
                AutoCode = sourceAudit.AutoCode,
                AuditTypeName = auditType?.DefaultAuditTypeName ?? "Unknown",
                DepartmentCount = departmentNames.Count,
                DepartmentNames = departmentNames,
                CriteriaCount = criteriaNames.Count,
                CriteriaNames = criteriaNames,
                AuditLocation = sourceAudit.AuditLocation,
                AuditPurpose = sourceAudit.AuditPurpose
            };
        }

        /// <summary>
        /// Build audit report data from JSON checklist using strongly-typed DTOs
        /// </summary>
        private async Task<List<dynamic>> BuildAuditReportDataFromJson(string jsonData, int auditPlanId, int type)
        {
            var reportData = new List<dynamic>();

            try
            {
                if (type == 1) // Clause-based
                {
                    var masters = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MastersDto>>(jsonData);
                    if (masters == null) return reportData;

                    foreach (var master in masters)
                    {
                        foreach (var clause in master.Clauses ?? new List<ClausesDto>())
                        {
                            foreach (var question in clause.Questions ?? new List<QuesDto>())
                            {
                                // Include question if it has been answered (findingId exists)
                                if (question.FindingId != null)
                                {
                                    // Collect all files for this question
                                    var allFiles = new List<QuestionFileReportDto>();

                                    // 1. Direct question files
                                    if (question.Files != null)
                                    {
                                        allFiles.AddRange(question.Files.Select(f => new QuestionFileReportDto
                                        {
                                            FileGuid = f.FileGuid ?? f.Id,
                                            FilePath = f.FilePath,
                                            FileName = f.FileName,
                                            FileExtension = f.FileExtension,
                                            ContentType = f.ContentType,
                                            IsImage = IsImageFile(f.FileExtension ?? f.ContentType)
                                        }));
                                    }

                                    // 2. Approved files from communications
                                    if (question.Communications != null)
                                    {
                                        foreach (var comm in question.Communications)
                                        {
                                            // Check Files property
                                            if (comm.Files != null)
                                            {
                                                allFiles.AddRange(comm.Files
                                                    .Where(f => string.Equals(f.ApprovalStatus, "Approved", StringComparison.OrdinalIgnoreCase))
                                                    .Select(f => new QuestionFileReportDto
                                                    {
                                                        FileGuid = f.FileGuid ?? f.Id,
                                                        FilePath = f.FilePath,
                                                        FileName = f.FileName,
                                                        FileExtension = f.FileExtension,
                                                        ContentType = f.ContentType,
                                                        IsImage = IsImageFile(f.FileExtension ?? f.ContentType)
                                                    }));
                                            }

                                            // Check Attachments property (alternative storage)
                                            if (comm.Attachments != null)
                                            {
                                                allFiles.AddRange(comm.Attachments
                                                    .Where(f => string.Equals(f.ApprovalStatus, "Approved", StringComparison.OrdinalIgnoreCase))
                                                    .Select(f => new QuestionFileReportDto
                                                    {
                                                        FileGuid = f.FileGuid ?? f.Id,
                                                        FilePath = f.FilePath,
                                                        FileName = f.FileName,
                                                        FileExtension = f.FileExtension,
                                                        ContentType = f.ContentType,
                                                        IsImage = IsImageFile(f.FileExtension ?? f.ContentType)
                                                    }));
                                            }
                                        }
                                    }

                                    reportData.Add(new
                                    {
                                        Name = master.MasterName ?? "",
                                        Id = master.MasterId,
                                        SubName = clause.ClauseName ?? "",
                                        SubId = clause.ClauseId,
                                        Question = question.Question ?? "",
                                        Description = question.Description ?? question.Question ?? "",
                                        QuestionId = question.QId,
                                        QuestionGuid = question.QuestionGuid,
                                        QCreator = question.CreatedBy ?? 0,
                                        auditfindingId = (int?)null,
                                        finding = question.FindingId,
                                        Count = 1,
                                        Files = allFiles
                                    });
                                }
                            }
                        }
                    }
                }
                else // Type 2 = Process-based
                {
                    var departments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DepartmentDto>>(jsonData);
                    if (departments == null) return reportData;

                    foreach (var department in departments)
                    {
                        foreach (var process in department.Processes ?? new List<ProcessDto>())
                        {
                            foreach (var question in process.Questions ?? new List<QuesDto>())
                            {
                                // Include question if it has been answered (findingId exists)
                                if (question.FindingId != null)
                                {
                                    // Collect all files for this question
                                    var allFiles = new List<QuestionFileReportDto>();

                                    // 1. Direct question files
                                    if (question.Files != null)
                                    {
                                        allFiles.AddRange(question.Files.Select(f => new QuestionFileReportDto
                                        {
                                            FileGuid = f.FileGuid ?? f.Id,
                                            FilePath = f.FilePath,
                                            FileName = f.FileName,
                                            FileExtension = f.FileExtension,
                                            ContentType = f.ContentType,
                                            IsImage = IsImageFile(f.FileExtension ?? f.ContentType)
                                        }));
                                    }

                                    // 2. Approved files from communications
                                    if (question.Communications != null)
                                    {
                                        foreach (var comm in question.Communications)
                                        {
                                            // Check Files property
                                            if (comm.Files != null)
                                            {
                                                allFiles.AddRange(comm.Files
                                                    .Where(f => string.Equals(f.ApprovalStatus, "Approved", StringComparison.OrdinalIgnoreCase))
                                                    .Select(f => new QuestionFileReportDto
                                                    {
                                                        FileGuid = f.FileGuid ?? f.Id,
                                                        FilePath = f.FilePath,
                                                        FileName = f.FileName,
                                                        FileExtension = f.FileExtension,
                                                        ContentType = f.ContentType,
                                                        IsImage = IsImageFile(f.FileExtension ?? f.ContentType)
                                                    }));
                                            }

                                            // Check Attachments property (alternative storage)
                                            if (comm.Attachments != null)
                                            {
                                                allFiles.AddRange(comm.Attachments
                                                    .Where(f => string.Equals(f.ApprovalStatus, "Approved", StringComparison.OrdinalIgnoreCase))
                                                    .Select(f => new QuestionFileReportDto
                                                    {
                                                        FileGuid = f.FileGuid ?? f.Id,
                                                        FilePath = f.FilePath,
                                                        FileName = f.FileName,
                                                        FileExtension = f.FileExtension,
                                                        ContentType = f.ContentType,
                                                        IsImage = IsImageFile(f.FileExtension ?? f.ContentType)
                                                    }));
                                            }
                                        }
                                    }

                                    reportData.Add(new
                                    {
                                        Name = department.DepartmentName ?? "",
                                        Id = department.DepartmentId,
                                        SubName = process.ProcessName ?? "",
                                        SubId = process.ProcessId,
                                        Question = question.Question ?? "",
                                        Description = question.Description ?? question.Question ?? "",
                                        QuestionId = question.QId,
                                        QuestionGuid = question.QuestionGuid,
                                        QCreator = question.CreatedBy ?? 0,
                                        auditfindingId = (int?)null,
                                        finding = question.FindingId,
                                        Count = 1,
                                        Files = allFiles
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to build audit report data from JSON", ex);
                return new List<dynamic>();
            }

            return reportData;
        }

        /// <summary>
        /// Build findings list from JSON checklist data for DevExpress report
        /// </summary>
        private async Task<List<GetAuditFindingForViewDto>> BuildFindingsFromJson(InternalAuditPlanChecklist checklist, int type, int auditPlanId)
        {
            var findingsList = new List<GetAuditFindingForViewDto>();

            try
            {
                // Get lookup data for mapping
                var allAuditCriteria = await _ltAuditCriteriaRepository.GetAllListAsync();
                var auditCriteriaDict = allAuditCriteria.ToDictionary(x => x.Id);

                // Get OrganizationUnit lookup for display names
                var allOrgUnits = await _organizationUnitRepository.GetAllListAsync();
                var orgUnitDict = allOrgUnits.ToDictionary(x => x.Id);

                // Get OrganizationProcess lookup for process names
                var allOrgProcesses = await _lookup_organizationProcessRepository.GetAllListAsync();
                var orgProcessDict = allOrgProcesses.ToDictionary(x => x.Id);

                if (type == 1) // Clause-based
                {
                    var masters = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
                    if (masters == null) return findingsList;

                    foreach (var master in masters)
                    {
                        foreach (var clause in master.Clauses ?? new List<ClausesDto>())
                        {
                            foreach (var question in clause.Questions ?? new List<QuesDto>())
                            {
                                // Only include questions with ReportFinding = true and finding data
                                if (question.ReportFinding && question.FindingId == 2) // Non-Compliant with ReportFinding
                                {
                                    // Use Findings list if available, otherwise use Finding object (backward compatibility)
                                    var findingsToProcess = question.Findings != null && question.Findings.Any()
                                        ? question.Findings
                                        : (question.Finding != null ? new List<AuditFindingDataDto> { question.Finding } : new List<AuditFindingDataDto>());

                                    // If no finding data exists yet but ReportFinding is true, create a placeholder entry
                                    if (!findingsToProcess.Any())
                                    {
                                        findingsToProcess.Add(new AuditFindingDataDto
                                        {
                                            Standard = null,
                                            Requirement = null,
                                            NCStatement = null,
                                            Finding = question.Description ?? "",
                                            Evidence = null,
                                            Classification = 2,
                                            OrganizationUnitId = null,
                                            FilePath = question.FilePath ?? ""
                                        });
                                    }

                                    foreach (var findingData in findingsToProcess)
                                    {
                                        // Collect files from JSON
                                        var myFiles = new List<Inspection.Dtos.IncidentFileDto>();

                                        // Files from finding data
                                        if (findingData.Files != null)
                                        {
                                            myFiles.AddRange(findingData.Files.Select(f => new Inspection.Dtos.IncidentFileDto
                                            {
                                                FileName = f.FileName,
                                                FilePath = f.FilePath,
                                                FileExtension = f.FileExtension,
                                                ContentType = f.ContentType,
                                                FileSize = f.FileSize ?? 0,
                                                URL = f.FilePath
                                            }));
                                        }

                                        // Files from question level
                                        if (question.Files != null)
                                        {
                                            myFiles.AddRange(question.Files.Select(f => new Inspection.Dtos.IncidentFileDto
                                            {
                                                FileName = f.FileName,
                                                FilePath = f.FilePath,
                                                FileExtension = f.FileExtension,
                                                ContentType = f.ContentType,
                                                FileSize = f.FileSize ?? 0,
                                                URL = f.FilePath
                                            }));
                                        }

                                        // Lookup OrganizationUnit display name
                                        string orgUnitDisplayName = "";
                                        if (findingData.OrganizationUnitId.HasValue && orgUnitDict.ContainsKey(findingData.OrganizationUnitId.Value))
                                        {
                                            orgUnitDisplayName = orgUnitDict[findingData.OrganizationUnitId.Value].DisplayName ?? "";
                                        }

                                        // Lookup OrganizationProcess name
                                        string orgProcessName = "";
                                        if (findingData.OrganizationProcessId.HasValue && orgProcessDict.ContainsKey(findingData.OrganizationProcessId.Value))
                                        {
                                            orgProcessName = orgProcessDict[findingData.OrganizationProcessId.Value].OrganizationProcessName ?? "";
                                        }

                                        findingsList.Add(new GetAuditFindingForViewDto
                                        {
                                            AuditFinding = new AuditFindingDto
                                            {
                                                Standard = findingData.Standard,
                                                Requirement = findingData.Requirement ?? "",
                                                NCStatement = findingData.NCStatement ?? "",
                                                Finding = findingData.Finding ?? question.Description ?? "",
                                                Evidence = findingData.Evidence ?? "",
                                                FilePath = findingData.FilePath ?? question.FilePath ?? "",
                                                Classification = findingData.Classification ?? 2,
                                                InternalAuditPlanId = auditPlanId,
                                                ChecklistQuestionId = question.QId,
                                                OrganizationUnitId = findingData.OrganizationUnitId ?? 0,
                                                OrganizationProcessId = findingData.OrganizationProcessId ?? 0,
                                                Id = 0 // JSON-based doesn't use database ID
                                            },
                                            ChecklistQuestionQuestion = question.Question,
                                            OrganizationUnitDisplayName = orgUnitDisplayName,
                                            OrganizationProcessOrganizationProcessName = orgProcessName,
                                            AuditCriteriaName = findingData.Standard.HasValue && auditCriteriaDict.ContainsKey(findingData.Standard.Value)
                                                ? auditCriteriaDict[findingData.Standard.Value].AuditCriteriaName
                                                : "",
                                            MyFiles = myFiles,
                                            NonConfirmatyFindingCount = 0,
                                            TotalFindingCount = 0
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
                else // Type 2 = Process-based
                {
                    var departments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);
                    if (departments == null) return findingsList;

                    foreach (var department in departments)
                    {
                        foreach (var process in department.Processes ?? new List<ProcessDto>())
                        {
                            foreach (var question in process.Questions ?? new List<QuesDto>())
                            {
                                // Only include questions with ReportFinding = true and finding data
                                if (question.ReportFinding && question.FindingId == 2) // Non-Compliant with ReportFinding
                                {
                                    // Use Findings list if available, otherwise use Finding object (backward compatibility)
                                    var findingsToProcess = question.Findings != null && question.Findings.Any()
                                        ? question.Findings
                                        : (question.Finding != null ? new List<AuditFindingDataDto> { question.Finding } : new List<AuditFindingDataDto>());

                                    // If no finding data exists yet but ReportFinding is true, create a placeholder entry
                                    if (!findingsToProcess.Any())
                                    {
                                        findingsToProcess.Add(new AuditFindingDataDto
                                        {
                                            Standard = null,
                                            Requirement = null,
                                            NCStatement = null,
                                            Finding = question.Description ?? "",
                                            Evidence = null,
                                            Classification = 2,
                                            OrganizationUnitId = null,
                                            FilePath = null
                                        });
                                    }

                                    foreach (var findingData in findingsToProcess)
                                    {
                                        // Collect files from JSON
                                        var myFiles = new List<Inspection.Dtos.IncidentFileDto>();

                                        // Files from finding data
                                        if (findingData.Files != null)
                                        {
                                            myFiles.AddRange(findingData.Files.Select(f => new Inspection.Dtos.IncidentFileDto
                                            {
                                                FileName = f.FileName,
                                                FilePath = f.FilePath,
                                                FileExtension = f.FileExtension,
                                                ContentType = f.ContentType,
                                                FileSize = f.FileSize ?? 0,
                                                URL = f.FilePath
                                            }));
                                        }

                                        // Files from question level
                                        if (question.Files != null)
                                        {
                                            myFiles.AddRange(question.Files.Select(f => new Inspection.Dtos.IncidentFileDto
                                            {
                                                FileName = f.FileName,
                                                FilePath = f.FilePath,
                                                FileExtension = f.FileExtension,
                                                ContentType = f.ContentType,
                                                FileSize = f.FileSize ?? 0,
                                                URL = f.FilePath
                                            }));
                                        }

                                        // Lookup OrganizationUnit display name - use finding data if available, otherwise use department
                                        string orgUnitDisplayName = department.DepartmentName ?? "";
                                        long orgUnitId = department.DepartmentId;
                                        if (findingData.OrganizationUnitId.HasValue)
                                        {
                                            orgUnitId = findingData.OrganizationUnitId.Value;
                                            if (orgUnitDict.ContainsKey(findingData.OrganizationUnitId.Value))
                                            {
                                                orgUnitDisplayName = orgUnitDict[findingData.OrganizationUnitId.Value].DisplayName ?? "";
                                            }
                                        }

                                        // Lookup OrganizationProcess name - use finding data if available, otherwise use process
                                        string orgProcessName = process.ProcessName ?? "";
                                        int orgProcessId = process.ProcessId;
                                        if (findingData.OrganizationProcessId.HasValue)
                                        {
                                            orgProcessId = findingData.OrganizationProcessId.Value;
                                            if (orgProcessDict.ContainsKey(findingData.OrganizationProcessId.Value))
                                            {
                                                orgProcessName = orgProcessDict[findingData.OrganizationProcessId.Value].OrganizationProcessName ?? "";
                                            }
                                        }

                                        findingsList.Add(new GetAuditFindingForViewDto
                                        {
                                            AuditFinding = new AuditFindingDto
                                            {
                                                Standard = findingData.Standard,
                                                Requirement = findingData.Requirement ?? "",
                                                NCStatement = findingData.NCStatement ?? "",
                                                Finding = findingData.Finding ?? question.Description ?? "",
                                                Evidence = findingData.Evidence ?? "",
                                                FilePath = findingData.FilePath ?? "",
                                                Classification = findingData.Classification ?? 2,
                                                InternalAuditPlanId = auditPlanId,
                                                ChecklistQuestionId = question.QId,
                                                OrganizationProcessId = orgProcessId,
                                                OrganizationUnitId = orgUnitId,
                                                Id = 0
                                            },
                                            ChecklistQuestionQuestion = question.Question,
                                            OrganizationProcessOrganizationProcessName = orgProcessName,
                                            OrganizationUnitDisplayName = orgUnitDisplayName,
                                            AuditCriteriaName = findingData.Standard.HasValue && auditCriteriaDict.ContainsKey(findingData.Standard.Value)
                                                ? auditCriteriaDict[findingData.Standard.Value].AuditCriteriaName
                                                : "",
                                            MyFiles = myFiles,
                                            NonConfirmatyFindingCount = 0,
                                            TotalFindingCount = 0
                                        });
                                    }
                                }
                            }
                        }
                    }
                }

                // Update counts
                int totalCount = findingsList.Count;
                foreach (var finding in findingsList)
                {
                    finding.NonConfirmatyFindingCount = totalCount;
                    finding.TotalFindingCount = totalCount;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to build findings from JSON", ex);
                return new List<GetAuditFindingForViewDto>();
            }

            return findingsList;
        }

        /// <summary>
        /// Helper method to determine if a file is an image based on extension or content type
        /// </summary>
        private bool IsImageFile(string extensionOrContentType)
        {
            if (string.IsNullOrWhiteSpace(extensionOrContentType))
                return false;

            var value = extensionOrContentType.ToLowerInvariant();

            // Check common image extensions
            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg", "jpg", "jpeg", "png", "gif", "bmp", "webp", "svg" };
            if (imageExtensions.Any(ext => value.Contains(ext)))
                return true;

            // Check content types
            if (value.StartsWith("image/"))
                return true;

            return false;
        }

        #endregion

        #region Audit Schedule Calendar

        /// <summary>
        /// Gets audit schedule data for calendar view with team members
        /// </summary>
        public async Task<AuditScheduleCalendarOutput> GetScheduleCalendarData(GetScheduleCalendarInput input)
        {
            var output = new AuditScheduleCalendarOutput();

            try
            {
                // Get current language for audit type translation
                var currentLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

                // Step 1: Get schedules with basic filtering (simplified query)
                var schedulesQuery = _internalAuditScheduleRepository.GetAll()
                    .Where(s => s.IsDeleted == false);

                // Apply audit type filter if specified (handles "All Audit Types" when null or 0)
                if (input.AuditTypeId.HasValue && input.AuditTypeId.Value > 0)
                {
                    schedulesQuery = schedulesQuery.Where(s => s.AuditTypeId == input.AuditTypeId.Value);
                }

                // Apply basic date filter on schedule date
                schedulesQuery = schedulesQuery.Where(s => s.Date >= input.FromDate && s.Date <= input.ToDate);

                var schedules = await schedulesQuery.ToListAsync();
                var scheduleIds = schedules.Select(s => s.Id).ToList();

                if (!scheduleIds.Any())
                {
                    return output;
                }

                // Step 2: Get plans for these schedules (separate query)
                var plans = await _internalAuditPlanRepository.GetAll()
                    .Where(p => scheduleIds.Contains(p.InternalAuditScheduleId))
                    .ToListAsync();

                var plansByScheduleId = plans.ToDictionary(p => p.InternalAuditScheduleId, p => p);
                var planIds = plans.Select(p => p.Id).ToList();

                // Step 3: Get audit types (separate query, no IgnoreQueryFilters in main query)
                var auditTypeIds = schedules.Where(s => s.AuditTypeId > 0).Select(s => s.AuditTypeId).Distinct().ToList();
                var auditTypes = await _ltAuditTypeRepository.GetAll()
                    .IgnoreQueryFilters()
                    .Where(at => auditTypeIds.Contains(at.Id))
                    .ToListAsync();

                // Step 4: Get translations for audit types
                var translations = await _autidTypeTranslateRepository.GetAll()
                    .Where(t => auditTypeIds.Contains(t.CoreId) && t.Language == currentLanguage)
                    .ToListAsync();

                // Create audit type name lookup
                var auditTypeNameLookup = new Dictionary<int, string>();
                foreach (var atId in auditTypeIds)
                {
                    var translation = translations.FirstOrDefault(t => t.CoreId == atId);
                    if (translation != null)
                    {
                        auditTypeNameLookup[atId] = translation.AuditTypeName;
                    }
                    else
                    {
                        var auditType = auditTypes.FirstOrDefault(at => at.Id == atId);
                        auditTypeNameLookup[atId] = auditType?.DefaultAuditTypeName ?? "";
                    }
                }

                // Step 5: Bulk load departments
                var departments = await (from dept in _internalAuditScheduleDepartmentsRepository.GetAll()
                                         join ou in _organizationUnitRepository.GetAll() on dept.OrganizationUnitId equals ou.Id
                                         where scheduleIds.Contains(dept.InternalAuditScheduleId)
                                         select new { dept.InternalAuditScheduleId, ou.DisplayName }).ToListAsync();

                // Step 6: Bulk load audit criteria
                var criteria = await (from crit in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                      join ac in _ltAuditCriteriaRepository.GetAll() on crit.LTAuditCriteriaId equals ac.Id
                                      where scheduleIds.Contains(crit.InternalAuditScheduleId)
                                      select new { crit.InternalAuditScheduleId, ac.AuditCriteriaName }).ToListAsync();

                // Step 7: Bulk load audit team members (only if there are plans)
                var teamMembers = new List<dynamic>();
                if (planIds.Any())
                {
                    teamMembers = await (from team in _internalAuditPlanAuditTeamRepository.GetAll()
                                         join user in _userRepository.GetAll() on team.AuditTeamId equals user.Id
                                         where planIds.Contains(team.InternalAuditPlanId)
                                         select new
                                         {
                                             team.InternalAuditPlanId,
                                             UserId = user.Id,
                                             user.Name,
                                             user.Surname
                                         }).ToListAsync<dynamic>();
                }

                // Step 8: Build the output DTOs
                foreach (var schedule in schedules)
                {
                    plansByScheduleId.TryGetValue(schedule.Id, out var plan);

                    var calendarDto = new AuditScheduleCalendarDto
                    {
                        Id = schedule.Id,
                        AutoCode = schedule.AutoCode,
                        Status = schedule.Status,
                        StatusName = GetStatusName(schedule.Status),
                        AuditTypeId = schedule.AuditTypeId,
                        AuditTypeName = schedule.AuditTypeId > 0 && auditTypeNameLookup.ContainsKey(schedule.AuditTypeId)
                            ? auditTypeNameLookup[schedule.AuditTypeId]
                            : "",
                        StartDate = plan?.StartDate ?? schedule.Date,
                        EndDate = plan?.EndDate ?? schedule.Date
                    };

                    // Get departments for this schedule
                    var scheduleDepts = departments.Where(d => d.InternalAuditScheduleId == schedule.Id)
                                                   .Select(d => d.DisplayName)
                                                   .ToList();
                    calendarDto.AuditScope = string.Join(", ", scheduleDepts);

                    // Get criteria for this schedule
                    var scheduleCriteria = criteria.Where(c => c.InternalAuditScheduleId == schedule.Id)
                                                   .Select(c => c.AuditCriteriaName)
                                                   .ToList();
                    calendarDto.AuditCriteria = string.Join(", ", scheduleCriteria);

                    // Get team members if plan exists
                    if (plan != null && teamMembers.Any())
                    {
                        var planTeam = teamMembers.Where(t => t.InternalAuditPlanId == plan.Id)
                                                  .Select(t => new AuditTeamMemberDto
                                                  {
                                                      UserId = (long)t.UserId,
                                                      Name = $"{t.Name} {t.Surname}".Trim(),
                                                      Initials = GetInitials((string)t.Name, (string)t.Surname)
                                                  })
                                                  .ToList();
                        calendarDto.AuditTeam = planTeam;
                    }

                    output.Schedules.Add(calendarDto);
                }

                // Sort by start date
                output.Schedules = output.Schedules.OrderBy(s => s.StartDate).ToList();
                output.TotalCount = output.Schedules.Count;
            }
            catch (Exception ex)
            {
                Logger.Error("Error in GetScheduleCalendarData", ex);
                throw;
            }

            return output;
        }

        /// <summary>
        /// Gets status name based on status ID (matches Audit Module status values)
        /// Status: 1=New, 2=InPlanning, 3=PlannedNotified, 4=Cancelled, 5=InProgress, 6=Completed, 7+=Reported
        /// </summary>
        private string GetStatusName(int? status)
        {
            return status switch
            {
                1 => L("New"),
                2 => L("InPlanning"),
                3 => L("PlannedNotified"),
                4 => L("Cancelled"),
                5 => L("InProgress"),
                6 => L("Completed"),
                _ => L("Reported")
            };
        }

        /// <summary>
        /// Gets initials from first and last name
        /// </summary>
        private string GetInitials(string firstName, string lastName)
        {
            var initials = "";
            if (!string.IsNullOrEmpty(firstName) && firstName.Length > 0)
                initials += firstName[0].ToString().ToUpper();
            if (!string.IsNullOrEmpty(lastName) && lastName.Length > 0)
                initials += lastName[0].ToString().ToUpper();
            return initials;
        }

        #endregion

        #region Audit Schedule Approval

        // ModuleId constant for AuditSchedule (16 = next available after BCPlan = 15)
        private const int AuditScheduleModuleId = 16;

        /// <summary>
        /// Sends the audit schedule for approval - generates PDF, uploads to Azure Blob, creates ProjectFile with workflow
        /// </summary>
        public async Task<GenerateSchedulePdfOutput> SendScheduleForApproval(SendScheduleForApprovalInput input)
        {
            var output = new GenerateSchedulePdfOutput();

            try
            {
                // Step 1: Get schedule calendar data
                var calendarData = await GetScheduleCalendarData(new GetScheduleCalendarInput
                {
                    AuditTypeId = input.AuditTypeId,
                    FromDate = input.FromDate,
                    ToDate = input.ToDate
                });

                // Step 2: Generate HTML content for PDF
                var htmlContent = GenerateScheduleHtml(calendarData, input);

                // Step 3: Convert HTML to PDF using PuppeteerSharp
                var pdfBytes = await GeneratePdfFromHtml(htmlContent);

                // Step 4: Generate unique filename with datetime
                var fileName = $"AuditSchedule_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                // Step 5: Upload to Azure Blob Storage
                var container = await _blobMethods.SetUpContainer();
                var targetPath = $"AuditSchedule/{fileName}";
                var blob = await _blobMethods.UploadFromByteArray(pdfBytes, targetPath, "application/pdf");
                var filePath = blob.Uri.AbsoluteUri;

                // Step 6: Create ProjectFile record with ModuleId for AuditSchedule
                var projectFile = new ProjectFile
                {
                    FileName = fileName,
                    FilePath = filePath,
                    FileExtension = ".pdf",
                    ContentType = "application/pdf",
                    FileSize = pdfBytes.Length,
                    ModuleId = AuditScheduleModuleId,
                    IsApproval = true,
                    IsApproved = false,
                    ResolutionStatus = 1, // Pending
                    FlowType = 3, // Custom workflow
                    TenantId = AbpSession.TenantId
                };

                var projectFileId = await _projectFileRepository.InsertAndGetIdAsync(projectFile);
                await CurrentUnitOfWork.SaveChangesAsync();

                // Step 7: Create workflow records from the workflow definition
                if (input.WorkflowDefinition != null && input.WorkflowDefinition.Stages != null)
                {
                    await CreateWorkflowRecords(projectFileId, input.WorkflowDefinition);
                }

                output.ProjectFileId = projectFileId;
                output.FilePath = filePath;
                output.FileName = fileName;
            }
            catch (Exception ex)
            {
                Logger.Error("Error in SendScheduleForApproval", ex);
                throw;
            }

            return output;
        }

        /// <summary>
        /// Creates workflow records for the ProjectFile based on the workflow definition
        /// </summary>
        private async Task CreateWorkflowRecords(int projectFileId, WorkflowDefinitionDto definition)
        {
            var workflowType = definition.WorkflowType;

            foreach (var stage in definition.Stages)
            {
                var isFirstStage = stage.StageNumber == 1;

                foreach (var step in stage.Steps)
                {
                    var workflow = new ProjectFileWorkflow
                    {
                        ProjectFileId = projectFileId,
                        UserId = step.UserId,
                        StageNumber = stage.StageNumber,
                        StageName = stage.StageName,
                        StepOrder = step.StepOrder,
                        IsParallelStep = stage.IsParallelStage,
                        WorkflowStepType = workflowType,
                        // Activate first stage users (or first user in serial mode)
                        ActivateFlow = isFirstStage && (stage.IsParallelStage || step.StepOrder == 1),
                        TenantId = AbpSession.TenantId
                    };

                    await _projectFileWorkflowRepository.InsertAsync(workflow);
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();
        }

        /// <summary>
        /// Generates HTML content for the Audit Schedule PDF
        /// </summary>
        // Primary color constant for PDF generation (matches application theme)
        private const string PrimaryColor = "#3699FF";
        private const string BaseUrl = "https://mynextlevel.online";

        private string GenerateScheduleHtml(AuditScheduleCalendarOutput calendarData, SendScheduleForApprovalInput input)
        {
            var html = new StringBuilder();

            html.Append($@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
        body {{ font-family: 'Segoe UI', Arial, sans-serif; font-size: 12px; color: #333; line-height: 1.6; }}
        .container {{ padding: 20px; }}
        .header {{ text-align: center; margin-bottom: 30px; padding-bottom: 20px; border-bottom: 2px solid {PrimaryColor}; }}
        .logo {{ max-height: 60px; margin-bottom: 10px; }}
        h1 {{ color: {PrimaryColor}; font-size: 24px; margin-bottom: 10px; }}
        .date-range {{ color: #666; font-size: 14px; }}

        .calendar-grid {{ margin-top: 20px; }}
        .month-card {{ margin-bottom: 30px; page-break-inside: avoid; }}
        .month-header {{ background: {PrimaryColor}; color: white; padding: 10px 15px; font-size: 16px; font-weight: bold; }}

        .audit-table {{ width: 100%; border-collapse: collapse; margin-top: 10px; }}
        .audit-table th {{ background: #f8f9fa; color: #333; padding: 10px; text-align: left; font-weight: 600; border: 1px solid #dee2e6; }}
        .audit-table td {{ padding: 8px 10px; border: 1px solid #dee2e6; vertical-align: top; }}
        .audit-table tr:nth-child(even) td {{ background: #f8f9fa; }}

        .status-badge {{ display: inline-block; padding: 3px 8px; border-radius: 3px; font-size: 10px; font-weight: 600; color: white; }}
        .status-new {{ background: #6c757d; }}
        .status-inplanning {{ background: #17a2b8; }}
        .status-plannednotified {{ background: #ffc107; color: #333; }}
        .status-cancelled {{ background: #dc3545; }}
        .status-inprogress {{ background: {PrimaryColor}; }}
        .status-completed {{ background: #28a745; }}
        .status-reported {{ background: #6610f2; }}

        .team-member {{ display: inline-block; width: 28px; height: 28px; border-radius: 50%; background: #6c757d; color: white; text-align: center; line-height: 28px; font-size: 10px; font-weight: bold; margin-right: 3px; }}
        .not-assigned {{ color: #dc3545; font-style: italic; font-size: 11px; }}

        .footer {{ margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; text-align: center; color: #666; font-size: 10px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>");

            // Add company logo - convert relative URL to absolute for PDF generation
            var logoUrl = input.CompanyLogoUrl;
            if (string.IsNullOrEmpty(logoUrl) && AbpSession.TenantId.HasValue)
            {
                // Auto-generate logo URL if not provided
                logoUrl = $"{BaseUrl}/TenantCustomization/GetLogo?tenantId={AbpSession.TenantId}";
            }
            else if (!string.IsNullOrEmpty(logoUrl) && logoUrl.StartsWith("/"))
            {
                // Convert relative URL to absolute
                logoUrl = BaseUrl + logoUrl;
            }

            if (!string.IsNullOrEmpty(logoUrl))
            {
                html.Append($"<img src='{logoUrl}' class='logo' alt='Company Logo' /><br>");
            }

            html.Append($@"
            <h1>{input.ReportTitle ?? "Audit Schedule"}</h1>
            <div class='date-range'>{input.FromDate:MMMM dd, yyyy} - {input.ToDate:MMMM dd, yyyy}</div>
        </div>
        <div class='calendar-grid'>");

            // Group schedules by month
            var schedulesByMonth = calendarData.Schedules
                .GroupBy(s => new { s.StartDate.Year, s.StartDate.Month })
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month);

            foreach (var monthGroup in schedulesByMonth)
            {
                var monthDate = new DateTime(monthGroup.Key.Year, monthGroup.Key.Month, 1);
                html.Append($@"
            <div class='month-card'>
                <div class='month-header'>{monthDate:MMMM yyyy}</div>
                <table class='audit-table'>
                    <thead>
                        <tr>
                            <th style='width: 10%;'>Code</th>
                            <th style='width: 15%;'>Status</th>
                            <th style='width: 15%;'>Dates</th>
                            <th style='width: 15%;'>Audit Type</th>
                            <th style='width: 20%;'>Scope</th>
                            <th style='width: 25%;'>Audit Team</th>
                        </tr>
                    </thead>
                    <tbody>");

                foreach (var schedule in monthGroup.OrderBy(s => s.StartDate))
                {
                    var statusClass = GetStatusClass(schedule.Status);
                    var teamHtml = GetTeamHtml(schedule.AuditTeam);

                    html.Append($@"
                        <tr>
                            <td>{schedule.AutoCode}</td>
                            <td><span class='status-badge {statusClass}'>{schedule.StatusName}</span></td>
                            <td>{schedule.StartDate:MMM dd} - {schedule.EndDate:MMM dd, yyyy}</td>
                            <td>{schedule.AuditTypeName}</td>
                            <td>{schedule.AuditScope}</td>
                            <td>{teamHtml}</td>
                        </tr>");
                }

                html.Append(@"
                    </tbody>
                </table>
            </div>");
            }

            html.Append($@"
        </div>
        <div class='footer'>
            Generated on {DateTime.Now:MMMM dd, yyyy HH:mm} | Total Schedules: {calendarData.TotalCount}
        </div>
    </div>
</body>
</html>");

            return html.ToString();
        }

        /// <summary>
        /// Gets CSS class for status badge
        /// </summary>
        private string GetStatusClass(int? status)
        {
            return status switch
            {
                1 => "status-new",
                2 => "status-inplanning",
                3 => "status-plannednotified",
                4 => "status-cancelled",
                5 => "status-inprogress",
                6 => "status-completed",
                _ => "status-reported"
            };
        }

        /// <summary>
        /// Generates HTML for audit team display
        /// </summary>
        private string GetTeamHtml(List<AuditTeamMemberDto> team)
        {
            if (team == null || !team.Any())
            {
                return "<span class='not-assigned'>Not Yet Assigned</span>";
            }

            var html = new StringBuilder();
            foreach (var member in team)
            {
                html.Append($"<span class='team-member' title='{member.Name}'>{member.Initials}</span>");
            }
            return html.ToString();
        }

        /// <summary>
        /// Converts HTML to PDF using PuppeteerSharp
        /// </summary>
        private async Task<byte[]> GeneratePdfFromHtml(string htmlContent)
        {
            // Download Chromium browser if not already downloaded
            var browserFetcher = new BrowserFetcher();
            await browserFetcher.DownloadAsync();

            // Launch headless browser
            await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = true,
                Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
            });

            await using var page = await browser.NewPageAsync();

            // Set content
            await page.SetContentAsync(htmlContent);

            // Wait for content to be fully loaded
            await page.WaitForNetworkIdleAsync();

            // Generate PDF
            var pdfOptions = new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                Landscape = true, // Better for calendar view
                MarginOptions = new MarginOptions
                {
                    Top = "20px",
                    Bottom = "20px",
                    Left = "15px",
                    Right = "15px"
                }
            };

            return await page.PdfDataAsync(pdfOptions);
        }

        /// <summary>
        /// Gets the approval history for Audit Schedule (ProjectFiles with ModuleId = AuditScheduleModuleId)
        /// </summary>
        public async Task<PagedResultDto<AuditScheduleApprovalHistoryDto>> GetApprovalHistory(GetAuditScheduleApprovalHistoryInput input)
        {
            var query = from pf in _projectFileRepository.GetAll()
                        join u in _userRepository.GetAll() on pf.CreatorUserId equals u.Id into userJoin
                        from user in userJoin.DefaultIfEmpty()
                        where pf.ModuleId == AuditScheduleModuleId
                        select new AuditScheduleApprovalHistoryDto
                        {
                            Id = pf.Id,
                            FileName = pf.FileName,
                            FilePath = pf.FilePath,
                            CreationTime = pf.CreationTime,
                            CreatorUserId = pf.CreatorUserId,
                            CreatorUserName = user != null ? user.Name + " " + user.Surname : "",
                            ResolutionStatus = pf.ResolutionStatus,
                            // ResolutionStatusName will be mapped after query execution
                            ApprovalDate = pf.ApprovalDate,
                            ApprovalNote = pf.Resolution
                        };

            // Apply filter on database-level properties only
            if (!string.IsNullOrWhiteSpace(input.Filter))
            {
                query = query.Where(x => x.FileName.Contains(input.Filter) || x.CreatorUserName.Contains(input.Filter));
            }

            var totalCount = await query.CountAsync();

            // Apply sorting
            if (!string.IsNullOrWhiteSpace(input.Sorting))
            {
                query = query.OrderBy(input.Sorting);
            }
            else
            {
                query = query.OrderByDescending(x => x.CreationTime);
            }

            // Apply paging and execute query
            var items = await query.Skip(input.SkipCount).Take(input.MaxResultCount).ToListAsync();

            // Map ResolutionStatusName in memory (after query execution)
            foreach (var item in items)
            {
                item.ResolutionStatusName = GetResolutionStatusName(item.ResolutionStatus);
            }

            return new PagedResultDto<AuditScheduleApprovalHistoryDto>(totalCount, items);
        }

        /// <summary>
        /// Gets the resolution status name
        /// </summary>
        private string GetResolutionStatusName(int? status)
        {
            return status switch
            {
                1 => L("Pending"),
                2 => L("Approved"),
                3 => L("Rejected"),
                4 => L("Draft"),
                5 => L("Obsolete"),
                _ => L("Unknown")
            };
        }

        #endregion

        #region Audit Intelligent Hub

        /// <summary>
        /// Get filter dropdown data for the hub sidebar
        /// </summary>
        public async Task<AuditHubFilterDataDto> GetAuditHubFilterData()
        {
            var schedules = await _internalAuditScheduleRepository.GetAll()
                .Select(s => new { s.Date })
                .ToListAsync();

            var years = schedules
                .Select(s => s.Date.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .Select(y => new AuditHubDropdownItem { Value = y.ToString(), Text = y.ToString() })
                .ToList();

            var quarters = new List<AuditHubDropdownItem>
            {
                new AuditHubDropdownItem { Value = "1", Text = "Q1 (Jan-Mar)" },
                new AuditHubDropdownItem { Value = "2", Text = "Q2 (Apr-Jun)" },
                new AuditHubDropdownItem { Value = "3", Text = "Q3 (Jul-Sep)" },
                new AuditHubDropdownItem { Value = "4", Text = "Q4 (Oct-Dec)" }
            };

            var departments = await _organizationUnitRepository.GetAll()
                .Select(d => new AuditHubDepartmentItem { Id = d.Id, DisplayName = d.DisplayName })
                .OrderBy(d => d.DisplayName)
                .ToListAsync();

            var auditTypes = await _ltAuditTypeRepository.GetAll()
                .Select(t => new AuditHubDropdownItem { Value = t.Id.ToString(), Text = t.DefaultAuditTypeName })
                .OrderBy(t => t.Text)
                .ToListAsync();

            return new AuditHubFilterDataDto
            {
                Years = years,
                Quarters = quarters,
                Departments = departments,
                AuditTypes = auditTypes
            };
        }

        /// <summary>
        /// Get filtered list of audits for the sidebar
        /// </summary>
        public async Task<List<AuditHubListItemDto>> GetAuditHubList(GetAuditHubListInput input)
        {
            var query = _internalAuditScheduleRepository.GetAll()
                .Where(s => s.IsArchive == false);

            if (input.Year.HasValue)
                query = query.Where(s => s.Date.Year == input.Year.Value);

            if (input.Quarter.HasValue)
            {
                int startMonth = (input.Quarter.Value - 1) * 3 + 1;
                int endMonth = startMonth + 2;
                query = query.Where(s => s.Date.Month >= startMonth && s.Date.Month <= endMonth);
            }

            if (input.AuditTypeId.HasValue)
                query = query.Where(s => s.AuditTypeId == input.AuditTypeId.Value);

            if (input.DepartmentId.HasValue)
            {
                var scheduleIds = await _internalAuditScheduleDepartmentsRepository.GetAll()
                    .Where(d => d.OrganizationUnitId == input.DepartmentId.Value)
                    .Select(d => d.InternalAuditScheduleId)
                    .ToListAsync();
                query = query.Where(s => scheduleIds.Contains(s.Id));
            }

            if (!string.IsNullOrWhiteSpace(input.SearchText))
            {
                var search = input.SearchText.Trim().ToLower();
                query = query.Where(s =>
                    (s.AuditPurpose != null && s.AuditPurpose.ToLower().Contains(search)) ||
                    (s.AuditLocation != null && s.AuditLocation.ToLower().Contains(search)) ||
                    (s.AuditSummary != null && s.AuditSummary.ToLower().Contains(search))
                );
            }

            var scheduleList = await query.OrderByDescending(s => s.Date)
                .Take(50)
                .ToListAsync();

            var result = new List<AuditHubListItemDto>();

            foreach (var schedule in scheduleList)
            {
                var plan = await _internalAuditPlanRepository.GetAll()
                    .Where(p => p.InternalAuditScheduleId == schedule.Id)
                    .Select(p => new { p.Id, p.Progress })
                    .FirstOrDefaultAsync();

                var auditType = await _ltAuditTypeRepository.GetAll()
                    .Where(t => t.Id == schedule.AuditTypeId)
                    .Select(t => t.DefaultAuditTypeName)
                    .FirstOrDefaultAsync();

                var deptIds = await _internalAuditScheduleDepartmentsRepository.GetAll()
                    .Where(d => d.InternalAuditScheduleId == schedule.Id)
                    .Select(d => d.OrganizationUnitId)
                    .ToListAsync();
                var deptNames = await _organizationUnitRepository.GetAll()
                    .Where(o => deptIds.Contains(o.Id))
                    .Select(o => o.DisplayName)
                    .ToListAsync();

                string leadAuditor = "";
                if (plan != null)
                {
                    var auditorId = await _internalAuditPlanAuditorRepository.GetAll()
                        .Where(a => a.InternalAuditPlanId == plan.Id)
                        .Select(a => a.AuditorId)
                        .FirstOrDefaultAsync();
                    if (auditorId > 0)
                        leadAuditor = await _userRepository.GetAll().Where(u => u.Id == auditorId).Select(u => u.FullName).FirstOrDefaultAsync() ?? "";
                }

                var statusName = schedule.StatusName;
                if (string.IsNullOrEmpty(statusName))
                {
                    if (schedule.IsCancel == true) statusName = "Cancelled";
                    else if (schedule.IsFinish == true) statusName = "Completed";
                    else if (schedule.Status.HasValue && schedule.Status.Value > 5) statusName = "Completed";
                    else statusName = "Active";
                }

                var iconClass = GetHubAuditIconClass(schedule.AuditTypeId);

                result.Add(new AuditHubListItemDto
                {
                    ScheduleId = schedule.Id,
                    PlanId = plan?.Id,
                    AuditName = schedule.AuditPurpose ?? "Audit #" + schedule.Id,
                    AuditCode = "AUD-" + schedule.Id.ToString("D4"),
                    AuditTypeName = auditType ?? "General",
                    AuditTypeId = schedule.AuditTypeId,
                    DepartmentNames = string.Join(", ", deptNames),
                    StatusName = statusName,
                    Status = schedule.Status,
                    Date = schedule.Date,
                    LeadAuditor = leadAuditor,
                    IconClass = iconClass,
                    Progress = plan?.Progress
                });
            }

            return result;
        }

        /// <summary>
        /// Get selection details for a specific audit
        /// </summary>
        public async Task<AuditHubSelectionDto> GetAuditHubSelection(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var plan = await _internalAuditPlanRepository.GetAll()
                .Where(p => p.InternalAuditScheduleId == scheduleId)
                .FirstOrDefaultAsync();

            var auditType = await _ltAuditTypeRepository.GetAll()
                .Where(t => t.Id == schedule.AuditTypeId)
                .Select(t => t.DefaultAuditTypeName)
                .FirstOrDefaultAsync();

            var deptIds = await _internalAuditScheduleDepartmentsRepository.GetAll()
                .Where(d => d.InternalAuditScheduleId == scheduleId)
                .Select(d => d.OrganizationUnitId)
                .ToListAsync();
            var deptNames = await _organizationUnitRepository.GetAll()
                .Where(o => deptIds.Contains(o.Id))
                .Select(o => o.DisplayName)
                .ToListAsync();

            var criteriaIds = await _internalAuditScheduleAuditCriteriasRepository.GetAll()
                .Where(c => c.InternalAuditScheduleId == scheduleId)
                .Select(c => c.LTAuditCriteriaId)
                .ToListAsync();
            var criteriaNames = await _ltAuditCriteriaRepository.GetAll()
                .Where(c => criteriaIds.Contains(c.Id))
                .Select(c => c.AuditCriteriaName)
                .ToListAsync();

            string leadAuditor = "";
            if (plan != null)
            {
                var auditorId = await _internalAuditPlanAuditorRepository.GetAll()
                    .Where(a => a.InternalAuditPlanId == plan.Id)
                    .Select(a => a.AuditorId)
                    .FirstOrDefaultAsync();
                if (auditorId > 0)
                    leadAuditor = await _userRepository.GetAll().Where(u => u.Id == auditorId).Select(u => u.FullName).FirstOrDefaultAsync() ?? "";
            }

            var statusName = schedule.StatusName;
            if (string.IsNullOrEmpty(statusName))
            {
                if (schedule.IsCancel == true) statusName = "Cancelled";
                else if (schedule.IsFinish == true) statusName = "Completed";
                else if (schedule.Status.HasValue && schedule.Status.Value > 5) statusName = "Completed";
                else statusName = "Active";
            }

            return new AuditHubSelectionDto
            {
                ScheduleId = scheduleId,
                PlanId = plan?.Id,
                AuditName = schedule.AuditPurpose ?? "Audit #" + scheduleId,
                AuditCode = "AUD-" + scheduleId.ToString("D4"),
                AuditTypeName = auditType ?? "General",
                DepartmentNames = string.Join(", ", deptNames),
                StatusName = statusName,
                Status = schedule.Status,
                Date = schedule.Date,
                TentativeDate = schedule.TentativeDate,
                LeadAuditor = leadAuditor,
                AuditPurpose = schedule.AuditPurpose,
                AuditLocation = schedule.AuditLocation,
                ManDays = plan?.ManDays,
                StartDate = plan?.StartDate,
                EndDate = plan?.EndDate,
                Progress = plan?.Progress,
                CriteriaNames = string.Join(", ", criteriaNames)
            };
        }

        /// <summary>
        /// Get audit team members
        /// </summary>
        public async Task<AuditHubTeamDto> GetAuditHubTeam(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var plan = await _internalAuditPlanRepository.GetAll()
                .Where(p => p.InternalAuditScheduleId == scheduleId)
                .FirstOrDefaultAsync();

            var teamMembers = new List<AuditHubTeamMemberDto>();
            string leadAuditor = "";

            if (plan != null)
            {
                var auditorIds = await _internalAuditPlanAuditorRepository.GetAll()
                    .Where(a => a.InternalAuditPlanId == plan.Id)
                    .Select(a => a.AuditorId)
                    .ToListAsync();

                bool isFirst = true;
                foreach (var auditorId in auditorIds)
                {
                    var user = await _userRepository.GetAll()
                        .Where(u => u.Id == auditorId)
                        .Select(u => new { u.Id, u.FullName, u.EmailAddress })
                        .FirstOrDefaultAsync();
                    if (user != null)
                    {
                        var dept = await GetHubUserDepartmentName(user.Id);
                        var role = isFirst ? "Lead Auditor" : "Auditor";
                        if (isFirst) leadAuditor = user.FullName;

                        teamMembers.Add(new AuditHubTeamMemberDto
                        {
                            UserId = user.Id,
                            Name = user.FullName,
                            Role = role,
                            Department = dept,
                            Email = user.EmailAddress
                        });
                        isFirst = false;
                    }
                }

                var teamIds = await _internalAuditPlanAuditTeamRepository.GetAll()
                    .Where(t => t.InternalAuditPlanId == plan.Id)
                    .Select(t => t.AuditTeamId)
                    .ToListAsync();

                foreach (var teamId in teamIds)
                {
                    var user = await _userRepository.GetAll()
                        .Where(u => u.Id == teamId)
                        .Select(u => new { u.Id, u.FullName, u.EmailAddress })
                        .FirstOrDefaultAsync();
                    if (user != null && !teamMembers.Any(m => m.UserId == user.Id))
                    {
                        var dept = await GetHubUserDepartmentName(user.Id);
                        teamMembers.Add(new AuditHubTeamMemberDto
                        {
                            UserId = user.Id,
                            Name = user.FullName,
                            Role = "Audit Team Member",
                            Department = dept,
                            Email = user.EmailAddress
                        });
                    }
                }
            }

            return new AuditHubTeamDto
            {
                AuditName = schedule.AuditPurpose ?? "Audit #" + scheduleId,
                LeadAuditor = leadAuditor,
                AuditDate = schedule.Date.ToString("MMM dd, yyyy"),
                TeamMembers = teamMembers,
                TotalMembers = teamMembers.Count,
                AuditorCount = teamMembers.Count(m => m.Role.Contains("Auditor")),
                TeamCount = teamMembers.Count(m => m.Role == "Audit Team Member")
            };
        }

        /// <summary>
        /// Get nonconformities for a specific audit
        /// </summary>
        public async Task<AuditHubNonconformitiesDto> GetAuditHubNonconformities(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var plan = await _internalAuditPlanRepository.GetAll()
                .Where(p => p.InternalAuditScheduleId == scheduleId)
                .FirstOrDefaultAsync();

            var findings = new List<AuditHubFindingItemDto>();

            if (plan != null)
            {
                var findingEntities = await _auditFindingRepository.GetAll()
                    .Where(f => f.InternalAuditPlanId == plan.Id)
                    .ToListAsync();

                foreach (var f in findingEntities)
                {
                    var standardName = "";
                    if (f.Standard.HasValue)
                        standardName = await _ltAuditCriteriaRepository.GetAll().Where(c => c.Id == f.Standard.Value).Select(c => c.AuditCriteriaName).FirstOrDefaultAsync() ?? "";

                    var deptName = "";
                    if (f.OrganizationUnitId.HasValue)
                        deptName = await _organizationUnitRepository.GetAll().Where(o => o.Id == f.OrganizationUnitId.Value).Select(o => o.DisplayName).FirstOrDefaultAsync() ?? "";

                    var processName = "";
                    if (f.OrganizationProcessId.HasValue)
                        processName = await _organizationProcessRepository.GetAll().Where(p => p.Id == f.OrganizationProcessId.Value).Select(p => p.OrganizationProcessName).FirstOrDefaultAsync() ?? "";

                    findings.Add(new AuditHubFindingItemDto
                    {
                        Id = f.Id,
                        FindingCode = "NC-" + f.Id.ToString("D3"),
                        Classification = f.Classification == 1 ? "Major" : f.Classification == 2 ? "Minor" : "Observation",
                        ClassificationId = f.Classification,
                        NCStatement = f.NCStatement,
                        Finding = f.Finding,
                        Requirement = f.Requirement,
                        StatusName = f.StatusName ?? GetHubFindingStatusName(f.Status),
                        Status = f.Status,
                        Standard = standardName,
                        Department = deptName,
                        Process = processName,
                        Evidence = f.Evidence,
                        CreationTime = f.CreationTime
                    });
                }
            }

            return new AuditHubNonconformitiesDto
            {
                AuditName = schedule.AuditPurpose ?? "Audit #" + scheduleId,
                TotalFindings = findings.Count,
                MajorCount = findings.Count(f => f.ClassificationId == 1),
                MinorCount = findings.Count(f => f.ClassificationId == 2),
                OpenCount = findings.Count(f => f.Status == 1 || f.Status == null),
                InProgressCount = findings.Count(f => f.Status == 2),
                ClosedCount = findings.Count(f => f.Status == 3),
                Findings = findings
            };
        }

        /// <summary>
        /// Get OFIs (findings with classification = 3 or observation)
        /// </summary>
        public async Task<AuditHubOFIsDto> GetAuditHubOFIs(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var plan = await _internalAuditPlanRepository.GetAll()
                .Where(p => p.InternalAuditScheduleId == scheduleId)
                .FirstOrDefaultAsync();

            var ofis = new List<AuditHubOFIItemDto>();
            if (plan != null)
            {
                var ofiFindings = await _auditFindingRepository.GetAll()
                    .Where(f => f.InternalAuditPlanId == plan.Id && (f.Classification == 3 || f.Classification == null))
                    .ToListAsync();

                foreach (var f in ofiFindings)
                {
                    var deptName = f.OrganizationUnitId.HasValue
                        ? await _organizationUnitRepository.GetAll().Where(o => o.Id == f.OrganizationUnitId.Value).Select(o => o.DisplayName).FirstOrDefaultAsync() ?? ""
                        : "";
                    var processName = f.OrganizationProcessId.HasValue
                        ? await _organizationProcessRepository.GetAll().Where(p => p.Id == f.OrganizationProcessId.Value).Select(p => p.OrganizationProcessName).FirstOrDefaultAsync() ?? ""
                        : "";

                    ofis.Add(new AuditHubOFIItemDto
                    {
                        Id = f.Id,
                        Description = f.Finding ?? f.NCStatement ?? "OFI #" + f.Id,
                        Department = deptName,
                        Process = processName,
                        StatusName = f.StatusName ?? GetHubFindingStatusName(f.Status),
                        Status = f.Status,
                        CreationTime = f.CreationTime
                    });
                }
            }

            return new AuditHubOFIsDto
            {
                AuditName = schedule.AuditPurpose ?? "Audit #" + scheduleId,
                TotalOFIs = ofis.Count,
                OFIs = ofis
            };
        }

        /// <summary>
        /// Get maturity matrix from checklist compliance
        /// </summary>
        public async Task<AuditHubMaturityDto> GetAuditHubMaturity(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var plan = await _internalAuditPlanRepository.GetAll()
                .Where(p => p.InternalAuditScheduleId == scheduleId).FirstOrDefaultAsync();

            var areas = new List<MaturityAreaDto>();
            int totalQuestions = 0, answeredQuestions = 0;

            if (plan != null)
            {
                var checklist = await _internalAuditPlanChecklistRepository.GetAll()
                    .Where(c => c.InternalAuditPlanId == plan.Id).FirstOrDefaultAsync();

                if (checklist != null && !string.IsNullOrEmpty(checklist.JsonData))
                {
                    try
                    {
                        var jsonData = JsonConvert.DeserializeObject<dynamic>(checklist.JsonData);
                        if (jsonData?.clauses != null)
                        {
                            foreach (var clause in jsonData.clauses)
                            {
                                string clauseTitle = clause.title?.ToString() ?? "Section";
                                int compliant = 0, nonCompliant = 0, notApplicable = 0, notAudited = 0;

                                if (clause.subClauses != null)
                                {
                                    foreach (var subClause in clause.subClauses)
                                    {
                                        if (subClause.questions != null)
                                        {
                                            foreach (var q in subClause.questions)
                                            {
                                                totalQuestions++;
                                                int? findingId = q.findingId != null ? (int?)Convert.ToInt32(q.findingId.ToString()) : null;
                                                if (findingId == 1) { compliant++; answeredQuestions++; }
                                                else if (findingId == 2) { nonCompliant++; answeredQuestions++; }
                                                else if (findingId == 4) { notApplicable++; answeredQuestions++; }
                                                else if (findingId == 3) { notAudited++; answeredQuestions++; }
                                                else { notAudited++; }
                                            }
                                        }
                                    }
                                }

                                int applicableTotal = compliant + nonCompliant;
                                double compPercent = applicableTotal > 0 ? Math.Round((double)compliant / applicableTotal * 100, 1) : 0;
                                int maturityLevel = compPercent >= 90 ? 5 : compPercent >= 75 ? 4 : compPercent >= 50 ? 3 : compPercent >= 25 ? 2 : 1;

                                areas.Add(new MaturityAreaDto
                                {
                                    AreaName = clauseTitle,
                                    TotalQuestions = compliant + nonCompliant + notApplicable + notAudited,
                                    CompliantCount = compliant,
                                    NonCompliantCount = nonCompliant,
                                    NotApplicableCount = notApplicable,
                                    NotAuditedCount = notAudited,
                                    CompliancePercent = compPercent,
                                    MaturityLevel = maturityLevel
                                });
                            }
                        }
                    }
                    catch { /* JSON parsing failed */ }
                }
            }

            int overallApplicable = areas.Sum(a => a.CompliantCount + a.NonCompliantCount);
            double overallScore = overallApplicable > 0 ? Math.Round((double)areas.Sum(a => a.CompliantCount) / overallApplicable * 5, 1) : 0;

            return new AuditHubMaturityDto
            {
                AuditName = schedule.AuditPurpose ?? "Audit #" + scheduleId,
                OverallScore = overallScore,
                TotalQuestions = totalQuestions,
                AnsweredQuestions = answeredQuestions,
                Areas = areas
            };
        }

        /// <summary>
        /// Get comprehensive audit summary
        /// </summary>
        public async Task<AuditHubSummaryDto> GetAuditHubSummary(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var plan = await _internalAuditPlanRepository.GetAll().Where(p => p.InternalAuditScheduleId == scheduleId).FirstOrDefaultAsync();
            var auditType = await _ltAuditTypeRepository.GetAll().Where(t => t.Id == schedule.AuditTypeId).Select(t => t.DefaultAuditTypeName).FirstOrDefaultAsync();

            var deptIds = await _internalAuditScheduleDepartmentsRepository.GetAll().Where(d => d.InternalAuditScheduleId == scheduleId).Select(d => d.OrganizationUnitId).ToListAsync();
            var deptNames = await _organizationUnitRepository.GetAll().Where(o => deptIds.Contains(o.Id)).Select(o => o.DisplayName).ToListAsync();
            var criteriaIds = await _internalAuditScheduleAuditCriteriasRepository.GetAll().Where(c => c.InternalAuditScheduleId == scheduleId).Select(c => c.LTAuditCriteriaId).ToListAsync();
            var criteriaNames = await _ltAuditCriteriaRepository.GetAll().Where(c => criteriaIds.Contains(c.Id)).Select(c => c.AuditCriteriaName).ToListAsync();

            string leadAuditor = "";
            if (plan != null)
            {
                var auditorId = await _internalAuditPlanAuditorRepository.GetAll().Where(a => a.InternalAuditPlanId == plan.Id).Select(a => a.AuditorId).FirstOrDefaultAsync();
                if (auditorId > 0) leadAuditor = await _userRepository.GetAll().Where(u => u.Id == auditorId).Select(u => u.FullName).FirstOrDefaultAsync() ?? "";
            }

            int totalFindings = 0, majorFindings = 0, minorFindings = 0, openFindings = 0, closedFindings = 0;
            if (plan != null)
            {
                var findings = await _auditFindingRepository.GetAll().Where(f => f.InternalAuditPlanId == plan.Id).ToListAsync();
                totalFindings = findings.Count;
                majorFindings = findings.Count(f => f.Classification == 1);
                minorFindings = findings.Count(f => f.Classification == 2);
                openFindings = findings.Count(f => f.Status == 1 || f.Status == null);
                closedFindings = findings.Count(f => f.Status == 3);
            }

            var maturity = await GetAuditHubMaturity(scheduleId);
            var statusName = schedule.StatusName;
            if (string.IsNullOrEmpty(statusName))
            {
                if (schedule.IsCancel == true) statusName = "Cancelled";
                else if (schedule.IsFinish == true) statusName = "Completed";
                else if (schedule.Status.HasValue && schedule.Status.Value > 5) statusName = "Completed";
                else statusName = "Active";
            }

            return new AuditHubSummaryDto
            {
                AuditName = schedule.AuditPurpose ?? "Audit #" + scheduleId,
                AuditPurpose = schedule.AuditPurpose, AuditObjective = schedule.Objective, AuditSummary = schedule.AuditSummary, Observation = schedule.Observation,
                AuditType = auditType ?? "General", LeadAuditor = leadAuditor,
                DepartmentNames = string.Join(", ", deptNames), CriteriaNames = string.Join(", ", criteriaNames),
                Date = schedule.Date, StartDate = plan?.StartDate, EndDate = plan?.EndDate, ManDays = plan?.ManDays, StatusName = statusName, Progress = plan?.Progress,
                TotalFindings = totalFindings, MajorFindings = majorFindings, MinorFindings = minorFindings, OpenFindings = openFindings, ClosedFindings = closedFindings,
                TotalQuestions = maturity.TotalQuestions,
                CompliantCount = maturity.Areas.Sum(a => a.CompliantCount), NonCompliantCount = maturity.Areas.Sum(a => a.NonCompliantCount),
                NotApplicableCount = maturity.Areas.Sum(a => a.NotApplicableCount), NotAuditedCount = maturity.Areas.Sum(a => a.NotAuditedCount),
                CompliancePercent = maturity.TotalQuestions > 0 ? Math.Round((double)maturity.Areas.Sum(a => a.CompliantCount) / Math.Max(1, maturity.Areas.Sum(a => a.CompliantCount + a.NonCompliantCount)) * 100, 1) : 0
            };
        }

        /// <summary>
        /// Get statistical analysis
        /// </summary>
        public async Task<AuditHubStatsDto> GetAuditHubStats(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var plan = await _internalAuditPlanRepository.GetAll().Where(p => p.InternalAuditScheduleId == scheduleId).FirstOrDefaultAsync();

            int totalFindings = 0, majorF = 0, minorF = 0, openF = 0, closedF = 0, inProgressF = 0, teamSize = 0;
            if (plan != null)
            {
                var findings = await _auditFindingRepository.GetAll().Where(f => f.InternalAuditPlanId == plan.Id).ToListAsync();
                totalFindings = findings.Count; majorF = findings.Count(f => f.Classification == 1); minorF = findings.Count(f => f.Classification == 2);
                openF = findings.Count(f => f.Status == 1 || f.Status == null); closedF = findings.Count(f => f.Status == 3); inProgressF = findings.Count(f => f.Status == 2);
                teamSize = await _internalAuditPlanAuditorRepository.GetAll().Where(a => a.InternalAuditPlanId == plan.Id).CountAsync()
                         + await _internalAuditPlanAuditTeamRepository.GetAll().Where(t => t.InternalAuditPlanId == plan.Id).CountAsync();
            }

            var maturity = await GetAuditHubMaturity(scheduleId);

            return new AuditHubStatsDto
            {
                AuditName = schedule.AuditPurpose ?? "Audit #" + scheduleId,
                TotalFindings = totalFindings, MajorFindings = majorF, MinorFindings = minorF,
                OpenFindings = openF, ClosedFindings = closedF, InProgressFindings = inProgressF,
                TotalQuestions = maturity.TotalQuestions, AnsweredQuestions = maturity.AnsweredQuestions,
                CompliantCount = maturity.Areas.Sum(a => a.CompliantCount), NonCompliantCount = maturity.Areas.Sum(a => a.NonCompliantCount),
                NotApplicableCount = maturity.Areas.Sum(a => a.NotApplicableCount), NotAuditedCount = maturity.Areas.Sum(a => a.NotAuditedCount),
                CompliancePercent = maturity.OverallScore > 0 ? Math.Round(maturity.OverallScore / 5 * 100, 1) : 0,
                TotalActivities = plan?.TotalActivities ?? 0, ManDays = plan?.ManDays, TeamSize = teamSize, Progress = plan?.Progress
            };
        }

        /// <summary>
        /// Get risk assessment based on findings distribution
        /// </summary>
        public async Task<AuditHubRiskDto> GetAuditHubRisk(int scheduleId)
        {
            var ncs = await GetAuditHubNonconformities(scheduleId);
            var riskAreas = ncs.Findings
                .GroupBy(f => string.IsNullOrEmpty(f.Department) ? "General" : f.Department)
                .Select(g => new AuditRiskAreaDto
                {
                    AreaName = g.Key, MajorCount = g.Count(f => f.ClassificationId == 1), MinorCount = g.Count(f => f.ClassificationId == 2),
                    RiskLevel = g.Any(f => f.ClassificationId == 1) ? "High" : g.Any(f => f.ClassificationId == 2) ? "Medium" : "Low"
                }).OrderByDescending(r => r.MajorCount).ThenByDescending(r => r.MinorCount).ToList();

            string overallRisk = ncs.MajorCount > 2 ? "High" : ncs.MajorCount > 0 ? "Medium-High" : ncs.MinorCount > 3 ? "Medium" : "Low";

            return new AuditHubRiskDto { AuditName = ncs.AuditName, TotalFindings = ncs.TotalFindings, MajorFindings = ncs.MajorCount, MinorFindings = ncs.MinorCount, OverallRiskLevel = overallRisk, RiskAreas = riskAreas };
        }

        /// <summary>
        /// Get recommendations from open findings
        /// </summary>
        public async Task<AuditHubRecommendationsDto> GetAuditHubRecommendations(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var ncs = await GetAuditHubNonconformities(scheduleId);
            return new AuditHubRecommendationsDto
            {
                AuditName = ncs.AuditName, AuditSummary = schedule.AuditSummary, Observation = schedule.Observation,
                TotalFindings = ncs.TotalFindings, OpenFindings = ncs.OpenCount,
                OpenFindingsList = ncs.Findings.Where(f => f.Status == 1 || f.Status == null).ToList()
            };
        }

        /// <summary>
        /// Get timeline with activities and milestones
        /// </summary>
        public async Task<AuditHubTimelineDto> GetAuditHubTimeline(int scheduleId)
        {
            var schedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var plan = await _internalAuditPlanRepository.GetAll().Where(p => p.InternalAuditScheduleId == scheduleId).FirstOrDefaultAsync();
            var items = new List<AuditTimelineItemDto>();

            items.Add(new AuditTimelineItemDto { Date = schedule.CreationTime, Title = L("AuditScheduled"), Description = schedule.AuditPurpose ?? "", Type = "schedule", IconClass = "fas fa-calendar-plus", StatusClass = "info" });
            items.Add(new AuditTimelineItemDto { Date = schedule.Date, Title = L("AuditDate"), Description = L("ScheduledAuditDate"), Type = "schedule", IconClass = "fas fa-calendar-check", StatusClass = "primary" });

            if (plan != null)
            {
                items.Add(new AuditTimelineItemDto { Date = plan.StartDate, Title = L("AuditPlanStarted"), Description = $"{plan.ManDays} " + L("ManDays"), Type = "plan", IconClass = "fas fa-play-circle", StatusClass = "success" });
                items.Add(new AuditTimelineItemDto { Date = plan.EndDate, Title = L("AuditPlanEndDate"), Description = L("TargetCompletionDate"), Type = "plan", IconClass = "fas fa-flag-checkered", StatusClass = plan.Progress >= 100 ? "success" : "warning" });

                var activities = await _internalAuditPlanRepository.GetAll()
                    .Where(p => p.Id == plan.Id).SelectMany(p => p.InternalAuditActivities)
                    .OrderBy(a => a.DayDate).ThenBy(a => a.StartTime).ToListAsync();

                foreach (var activity in activities)
                {
                    items.Add(new AuditTimelineItemDto
                    {
                        Date = activity.DayDate, Title = activity.Description ?? L("AuditActivity"),
                        Description = $"{activity.StartTime:hh\\:mm} - {activity.EndTime:hh\\:mm}" + (activity.IsFinished == true ? " (" + L("Completed") + ")" : ""),
                        Type = "activity", IconClass = "fas fa-tasks", StatusClass = activity.IsFinished == true ? "success" : "secondary"
                    });
                }

                var findings = await _auditFindingRepository.GetAll().Where(f => f.InternalAuditPlanId == plan.Id).OrderBy(f => f.CreationTime).ToListAsync();
                foreach (var finding in findings)
                {
                    items.Add(new AuditTimelineItemDto
                    {
                        Date = finding.CreationTime,
                        Title = (finding.Classification == 1 ? "Major" : finding.Classification == 2 ? "Minor" : "Observation") + " Finding",
                        Description = finding.NCStatement ?? finding.Finding ?? "",
                        Type = "finding", IconClass = finding.Classification == 1 ? "fas fa-exclamation-circle" : "fas fa-exclamation-triangle",
                        StatusClass = finding.Classification == 1 ? "danger" : "warning"
                    });
                }
            }

            return new AuditHubTimelineDto { AuditName = schedule.AuditPurpose ?? "Audit #" + scheduleId, TimelineItems = items.OrderBy(i => i.Date).ToList() };
        }

        /// <summary>
        /// Compare audits of the same type
        /// </summary>
        public async Task<AuditHubCompareDto> GetAuditHubCompare(int scheduleId)
        {
            var currentSchedule = await _internalAuditScheduleRepository.GetAsync(scheduleId);
            var relatedSchedules = await _internalAuditScheduleRepository.GetAll()
                .Where(s => s.AuditTypeId == currentSchedule.AuditTypeId && s.IsArchive == false)
                .OrderByDescending(s => s.Date).Take(10).ToListAsync();

            var audits = new List<AuditCompareItemDto>();
            foreach (var s in relatedSchedules)
            {
                var plan = await _internalAuditPlanRepository.GetAll().Where(p => p.InternalAuditScheduleId == s.Id).FirstOrDefaultAsync();
                var auditType = await _ltAuditTypeRepository.GetAll().Where(t => t.Id == s.AuditTypeId).Select(t => t.DefaultAuditTypeName).FirstOrDefaultAsync();
                int totalF = 0, majorF = 0, minorF = 0, teamSize = 0;
                if (plan != null)
                {
                    var findings = await _auditFindingRepository.GetAll().Where(f => f.InternalAuditPlanId == plan.Id).ToListAsync();
                    totalF = findings.Count; majorF = findings.Count(f => f.Classification == 1); minorF = findings.Count(f => f.Classification == 2);
                    teamSize = await _internalAuditPlanAuditorRepository.GetAll().Where(a => a.InternalAuditPlanId == plan.Id).CountAsync()
                             + await _internalAuditPlanAuditTeamRepository.GetAll().Where(t => t.InternalAuditPlanId == plan.Id).CountAsync();
                }
                var statusName = s.StatusName ?? (s.IsCancel == true ? "Cancelled" : s.IsFinish == true ? "Completed" : "Active");

                audits.Add(new AuditCompareItemDto
                {
                    ScheduleId = s.Id, AuditName = s.AuditPurpose ?? "Audit #" + s.Id, Date = s.Date,
                    AuditType = auditType ?? "General", StatusName = statusName,
                    TotalFindings = totalF, MajorFindings = majorF, MinorFindings = minorF,
                    ManDays = plan?.ManDays, TeamSize = teamSize
                });
            }

            return new AuditHubCompareDto { Audits = audits };
        }

        // Hub helper methods
        private string GetHubAuditIconClass(int auditTypeId)
        {
            return auditTypeId switch { 1 => "fas fa-clipboard-check", 2 => "fas fa-cogs", 3 => "fas fa-chart-line", 4 => "fas fa-truck", 5 => "fas fa-handshake", 6 => "fas fa-server", _ => "fas fa-search" };
        }

        private string GetHubFindingStatusName(int? status)
        {
            return status switch { 1 => "Open", 2 => "In Progress", 3 => "Closed", _ => "Open" };
        }

        private async Task<string> GetHubUserDepartmentName(long userId)
        {
            var orgUnit = await _organizationUnitRepository.GetAll()
                .Join(_userRepository.GetAll().Where(u => u.Id == userId).SelectMany(u => u.OrganizationUnits),
                    ou => ou.Id, uou => uou.OrganizationUnitId, (ou, uou) => ou.DisplayName)
                .FirstOrDefaultAsync();
            return orgUnit ?? "";
        }

        #endregion

    }

}