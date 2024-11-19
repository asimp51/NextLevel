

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

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules)]
    public class InternalAuditSchedulesAppService : GRCAppServiceBase, IInternalAuditSchedulesAppService
    {
		private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
		private readonly IInternalAuditSchedulesExcelExporter _internalAuditSchedulesExcelExporter;
		private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
		private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
		private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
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

        public InternalAuditSchedulesAppService(IRepository<Report> reportRepository,IRepository<OrganizationProcess, int> lookup_organizationProcessRepository,IRepository<ChecklistQuestion, int> lookup_checklistQuestionRepository,IBlobMethods blobMethods,IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository,IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository,IRepository<AuditFinding> auditFindingRepository,IRepository<AuditQuestion> auditQuestionRepository,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IRepository<User, long> userRepository, IStoreProcedureRepository storeProcedureRepository,IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository,IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IInternalAuditSchedulesExcelExporter internalAuditSchedulesExcelExporter, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository)
		{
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
			
			var filteredInternalAuditSchedules = _internalAuditScheduleRepository.GetAll()
				.Include(c=>c.InternalAuditPlans).ThenInclude(c=>c.InternalAuditPlanChecklists)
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

			var pagedAndFilteredInternalAuditSchedules = filteredInternalAuditSchedules
                .OrderBy(input.Sorting ?? "id desc")
                .PageBy(input);
			var AuditorRole = (from u in _userRepository.GetAllList()
							   join ur in _userRoleRepository.GetAllList() on u.Id equals ur.UserId
							   join r in _roleRepository.GetAllList() on ur.RoleId equals r.Id
							   where (r.Name == StaticRoleNames.Tenants.Auditor || r.Name == StaticRoleNames.Tenants.ManagementRepresentative) && u.Id == AbpSession.UserId
							   select u).FirstOrDefault();

			var internalAuditSchedules = from o in pagedAndFilteredInternalAuditSchedules
										// join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
										// from ia in ps1.DefaultIfEmpty()
										// join iac in _internalAuditPlanChecklistRepository.GetAll() on ia.Id equals iac.InternalAuditPlanId into ps2
										// from iac in ps2.DefaultIfEmpty()
										 let Department = (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
														   join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
														   where o.Id == o1.InternalAuditScheduleId
														   select o2.DisplayName).ToList()
										 let Criteria = (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
														 join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
														 where o.Id == o1.InternalAuditScheduleId
														 select o2.AuditCriteriaName).ToList()
										 // join o1 in _internalAuditScheduleDepartmentRepository.GetAll() on o.Id equals o1.InternalAuditScheduleId
										 //join o2 in _internalAuditScheduleAuditCriteriaRepository.GetAll() on o.Id equals o2.InternalAuditScheduleId
										 let InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(o.InternalAuditPlans)
										let InternalAuditPlansCheckList = ObjectMapper.Map<InternalAuditPlanChecklistDto>(o.InternalAuditPlans.InternalAuditPlanChecklists)
										 select new GetInternalAuditScheduleForViewDto()
										 {
											 InternalAuditSchedule = new InternalAuditScheduleDto
											 {
												 AuditType = AuditTypeName(o.AuditTypeId),
												 AuditLocation = o.AuditLocation,
												 AuditPurpose = o.AuditPurpose,
												 CustomerId = o.CustomerId,
												 Date = o.Date,
												 OrganizationName = o.OrganizationName,
												 CustomerName = o.CustomerName,
												 SupplierName = o.SupplierName,
                                                 AutoCode = o.AutoCode,
												 SupplierId = o.SupplierId,
												 Id = o.Id,
												 AuditTypeId = o.AuditTypeId,
												 Status = o.Status,
												 CancelReason = o.CancelReason,
												 Procedure=o.Procedure,
												 Control=o.Control,
												 Metrics=o.Metrics,
												 Improvement=o.Improvement,
												 isAuditor = AuditorRole == null ? false : true
											 },
											 AuditCriteria = string.Join(", ", Criteria),
											 OrganizationUnit = string.Join(", ", Department),
											 InternalAuditPlan = InternalAuditPlans,
											 InternalAuditPlanChecklist = InternalAuditPlansCheckList,
											// ComplianceMeter = InternalAuditPlans == null ? null : GetByAuditFor(ia.Id)

				//LTAuditCriteria = new LTAuditCriteriaDto
				//{
				// AuditCriteriaName = (from o1 in _ltAuditCriteriaRepository.GetAll() where (o1.Id == o2.LTAuditCriteriaId) select o1.AuditCriteriaName).FirstOrDefault()
				//},
				//OrganizationUnit = new OrganizationUnitDto
				//{
				// DisplayName = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o1.Id select o1.DisplayName).FirstOrDefault()
				//}

			};

			var totalCount = await filteredInternalAuditSchedules.CountAsync();
			

			return new PagedResultDto<GetInternalAuditScheduleForViewDto>(
				totalCount,
				await internalAuditSchedules.ToListAsync()
			);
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
			int Id = 0;

			if (input.Id == null)
            {
				Id= await Create(input);
            }
            else
            {
				Id= await Update(input);
            }


			return Id;

       	}
		public static string AuditTypeName(int id)
        {
			var AuditTypeList = new List<LTAuditType>
	{
		new LTAuditType { Id = 1, AuditTypeName = "Internal Audit" },
		new LTAuditType { Id = 2, AuditTypeName = "Operational Audit" },
		new LTAuditType { Id = 3, AuditTypeName = "Financial Audit" },
		new LTAuditType { Id = 4, AuditTypeName = "Supply Chain Audit" },
		new LTAuditType { Id = 5, AuditTypeName = "Customer Audit" },
		new LTAuditType { Id = 6, AuditTypeName = "External Audit" },

	};
			string AuditTypeName = AuditTypeList.Where(c => c.Id == id).Select(c => c.AuditTypeName).FirstOrDefault();
				return AuditTypeName;
		}

		[AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create)]
		 protected virtual async Task<int> Create(CreateOrEditInternalAuditScheduleDto input)
         {
			var internalAuditSchedule = ObjectMapper.Map<InternalAuditSchedule>(input);

			internalAuditSchedule.Status = 1;
			if (AbpSession.TenantId != null)
			{
				internalAuditSchedule.TenantId = (int?)AbpSession.TenantId;
			}
			int Id = await _internalAuditScheduleRepository.InsertAndGetIdAsync(internalAuditSchedule);
			if (input.MemberedOrganizationUnits != null)
			{
				foreach (var item in input.MemberedOrganizationUnits)
				{
					var internalAuditScheduleDepartment = new InternalAuditScheduleDepartments();

					internalAuditScheduleDepartment.InternalAuditScheduleId = Id;
					internalAuditScheduleDepartment.OrganizationUnitId = Convert.ToInt64(item);
                    if (AbpSession.TenantId != null)
                    {
                        internalAuditScheduleDepartment.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _internalAuditScheduleDepartmentsRepository.InsertAsync(internalAuditScheduleDepartment);
				}
			}
			if (input.MemberedAuditCriteria != null)
			{
				foreach (var item in input.MemberedAuditCriteria)
				{
					var internalAuditScheduleAuditCriteria = new InternalAuditScheduleAuditCriterias();
					internalAuditScheduleAuditCriteria.InternalAuditScheduleId = Id;
					internalAuditScheduleAuditCriteria.LTAuditCriteriaId = Convert.ToInt32(item);
                    if (AbpSession.TenantId != null)
                    {
                        internalAuditScheduleAuditCriteria.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _internalAuditScheduleAuditCriteriasRepository.InsertAsync(internalAuditScheduleAuditCriteria);
				}
			}
			return Id;
		}

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Edit)]
		 protected virtual async Task<int> Update(CreateOrEditInternalAuditScheduleDto input)
         {
			var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync((int)input.Id);
			int Id = 0;
			if (input.Confidentiality != null)
			{
				internalAuditSchedule.Confidentiality = input.Confidentiality;
			}
			else if (input.Objective != null)
			{
				internalAuditSchedule.Objective = input.Objective;
			}
			else if(input.AuditSummary != null)
			{
				internalAuditSchedule.AuditSummary = input.AuditSummary;
			}
			else if(input.Observation != null)
			{
				internalAuditSchedule.Observation = input.Observation;
			}
			else if (input.Procedure != null)
			{
				internalAuditSchedule.Procedure = input.Procedure;
			}
			else if (input.Improvement != null)
			{
				internalAuditSchedule.Improvement = input.Improvement;
			}
			else if (input.Control != null)
			{
				internalAuditSchedule.Control = input.Control;
			}
			else if (input.Metrics != null)
			{
				internalAuditSchedule.Metrics = input.Metrics;
			}
			else if(input.CancelReason != null)
			{
				internalAuditSchedule.Status = 4;
				internalAuditSchedule.CancelReason = input.CancelReason;
			}
			else if(input.Status== (int?)GRC.Status.ModuleStatusNames.Audit.Completed)
            {
				internalAuditSchedule.Status = input.Status;
				Id = await _internalAuditScheduleRepository.InsertOrUpdateAndGetIdAsync(internalAuditSchedule);

			}
			else if (input.Status == (int?)GRC.Status.ModuleStatusNames.Audit.PlannedNotified)
			{
				internalAuditSchedule.Status = input.Status;
				Id = await _internalAuditScheduleRepository.InsertOrUpdateAndGetIdAsync(internalAuditSchedule);

			}
			else if (input.Status == (int?)GRC.Status.ModuleStatusNames.Audit.InProgress)
			{
				internalAuditSchedule.Status = input.Status;
				Id = await _internalAuditScheduleRepository.InsertOrUpdateAndGetIdAsync(internalAuditSchedule);

			}
			else if (input.Status == (int?)GRC.Status.ModuleStatusNames.Audit.Reported)
			{
				internalAuditSchedule.Status = input.Status;
				Id = await _internalAuditScheduleRepository.InsertOrUpdateAndGetIdAsync(internalAuditSchedule);

			}
			else
			{
				internalAuditSchedule.Status= (int?)GRC.Status.ModuleStatusNames.Audit.Completed;
				Id = await _internalAuditScheduleRepository.InsertOrUpdateAndGetIdAsync(internalAuditSchedule);

				//    var MOU = (from ou in _internalAuditScheduleDepartmentsRepository.GetAll()
				//               where ou.InternalAuditScheduleId == input.Id
				//               select ou).ToList();
				//    foreach (var item in MOU)
				//    {
				//        var internalAuditScheduleDepartment = await _internalAuditScheduleDepartmentsRepository.GetAsync(item.Id);
				//        await _internalAuditScheduleDepartmentsRepository.DeleteAsync(internalAuditScheduleDepartment);

				//    }
				//    var MAC = (from ou in _internalAuditScheduleAuditCriteriasRepository.GetAll()
				//               where ou.InternalAuditScheduleId == input.Id
				//               select ou).ToList();
				//    foreach (var item in MAC)
				//    {
				//        var internalAuditScheduleAuditCriteria = await _internalAuditScheduleAuditCriteriasRepository.GetAsync(item.Id);
				//        await _internalAuditScheduleAuditCriteriasRepository.DeleteAsync(internalAuditScheduleAuditCriteria);
				//    }

				//    foreach (var item in input.MemberedOrganizationUnits)
				//    {
				//        var internalAuditScheduleDepartment = new InternalAuditScheduleDepartments();
				//        internalAuditScheduleDepartment.InternalAuditScheduleId = input.Id.Value;
				//        internalAuditScheduleDepartment.OrganizationUnitId = Convert.ToInt64(item);

				//        await _internalAuditScheduleDepartmentsRepository.InsertAsync(internalAuditScheduleDepartment);
				//    }
				//    foreach (var item in input.MemberedAuditCriteria)
				//    {
				//        var internalAuditScheduleAuditCriteria = new InternalAuditScheduleAuditCriterias();
				//        internalAuditScheduleAuditCriteria.InternalAuditScheduleId = input.Id.Value;
				//        internalAuditScheduleAuditCriteria.LTAuditCriteriaId = Convert.ToInt32(item);

				//        await _internalAuditScheduleAuditCriteriasRepository.InsertAsync(internalAuditScheduleAuditCriteria);
				//    }
			}
			return Id;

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
        public async Task<AuditReportViewModel> GetAuditReport(int auditPlanId, int type)
        {
            var model = new AuditReportViewModel
            {
                Type = type,
                AuditReports = new List<AuditReportDto>()
            };

            // Fetch internal audit schedules and related data  
            var internalAuditSchedules = (from o in _internalAuditScheduleRepository.GetAll()
                                          join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                                          from ia in ps1.DefaultIfEmpty()


                                          let InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia)
                                          where ia.Id == auditPlanId

                                          let DepartmentName = (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                                join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                                                where o1.InternalAuditScheduleId == o.Id
                                                                select o2.DisplayName).ToList()

                                          let AuditTeam = (from o1 in _internalAuditPlanAuditTeamRepository.GetAll()
                                                           join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                                                           where o1.InternalAuditPlanId == auditPlanId
                                                           select o2).ToList()
                                          let LeadAuditor = (from o1 in _internalAuditPlanAuditorRepository.GetAll()
                                                             join o2 in _userRepository.GetAll() on o1.AuditorId equals o2.Id
                                                             where o1.InternalAuditPlanId == auditPlanId
                                                             select o2).ToList()
                                          let AuditCriteriaName = (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                                   join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                                                   where o1.InternalAuditScheduleId == o.Id
                                                                   select o2.AuditCriteriaName).ToList()

                                          select new GetInternalAuditScheduleForViewDto()
                                          {
                                              InternalAuditSchedule = new InternalAuditScheduleDto
                                              {
                                                    
                                                   AuditType = o.AuditTypeId ==1 ? "Internal Audit" : o.AuditTypeId==2 ? "Operational Audit" : "Financial Audit" ,
                                                  AuditLocation = o.AuditLocation,
                                                  AuditPurpose = o.AuditPurpose,
                                                  CustomerId = o.CustomerId,
                                                  Date = o.Date,
                                                  OrganizationName = o.OrganizationName,
                                                  SupplierId = o.SupplierId,
                                                  Id = o.Id,
                                                  AuditTypeId = o.AuditTypeId,
                                                  Status = o.Status,
                                                  CancelReason = o.CancelReason,
                                                  Confidentiality = o.Confidentiality,
                                                  AuditSummary = o.AuditSummary,
                                                  Objective = o.Objective,
                                                  Observation = o.Observation,

                                              },
                                              InternalAuditPlan = InternalAuditPlans,
                                              AuditCriteria = string.Join(", ", AuditCriteriaName),
                                              OrganizationUnit = string.Join(", ", DepartmentName),
                                              Auditor = ObjectMapper.Map<List<UserListDto>>(LeadAuditor),
                                              AuditTeam = ObjectMapper.Map<List<UserListDto>>(AuditTeam),
                                              TenantName = TenantManager.FindById((int)AbpSession.TenantId).Name
                                          }).FirstOrDefault();


            model.InternalAuditSchedule = internalAuditSchedules;

			var queryResult = (from o in _auditFindingRepository.GetAll()
									 join o1 in _lookup_checklistQuestionRepository.GetAll() on o.ChecklistQuestionId equals o1.Id into j1
									 from s1 in j1.DefaultIfEmpty()
									 join o2 in _lookup_organizationProcessRepository.GetAll() on o.OrganizationProcessId equals o2.Id into j2
									 from s2 in j2.DefaultIfEmpty()
									 join o3 in _organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o3.Id into j3
									 from s3 in j3.DefaultIfEmpty()
									 join o4 in _ltAuditCriteriaRepository.GetAll() on o.Standard equals o4.Id into j4
									 from s4 in j4.DefaultIfEmpty()
									 where o.InternalAuditPlanId == auditPlanId

									 select new
									 {
										 o,
										 s1,
										 s2,
										 s3,
										 s4
									 }).ToList();

			// Create a list of tasks to fetch files asynchronously
			var findingsTasks = queryResult.Select(async x => new GetAuditFindingForViewDto
			{
				AuditFinding = new AuditFindingDto
				{
					Standard = x.o.Standard,
					Requirement = x.o.Requirement,
					Finding = x.o.Finding,
					Evidence = x.o.Evidence,
					FilePath = x.o.FilePath,
					Classification = x.o.Classification,
					InternalAuditPlanId = x.o.InternalAuditPlanId,
					Id = x.o.Id
				},
				ChecklistQuestionQuestion = x.s1?.Question ?? "",
				OrganizationProcessOrganizationProcessName = x.s2?.OrganizationProcessName ?? "",
				OrganizationUnitDisplayName = x.s3?.DisplayName ?? "",
				AuditCriteriaName = x.s4?.AuditCriteriaName ?? "",
				MyFiles = await GetFilesInSubfolder("AuditPlan/" + x.o.InternalAuditPlanId + "/" + x.o.ChecklistQuestionId)
			}).ToList();


			var findings = await Task.WhenAll(findingsTasks);
			model.Findings = findings.ToList();
			model.FindingCount1 = findings.Count(c => c.AuditFinding.Classification == 1);
			model.FindingCount2 = findings.Count(c => c.AuditFinding.Classification == 2);
			model.FindingCount3 = findings.Count(c => c.AuditFinding.Classification == 3);
			model.FindingCount4 = findings.Count(c => c.AuditFinding.Classification == 4);

			// Fetch and process data based on type  
			var parameters = new SqlParameter[] { new SqlParameter("@PlanId", auditPlanId) };
            var data2 = type == 1
                ? await _storeProcedureRepository.GetStoreProcedureService("AuditReportByClause", parameters)
                : await _storeProcedureRepository.GetStoreProcedureService("AuditReportByProcess", parameters);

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
                data21.Add((fcount * 100) / count);
            }

            model.MainClause = data31;
            model.MainClausePer = data21;
            var total = data2.Where(c => c.finding == 1 || c.finding == 2).Count();
            var f3 = data2.Where(c => c.finding == 1).Count();
            var f3count = (f3 * 100) / total;
            model.TotalFindings = f3count;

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
                        var q1 = new PercentageDto
                        {
                            Question = itm1.Question,
                            Description = itm1.Description,
                            QuestionId = itm1.QuestionId,
                            CreatorUserId = itm1.QCreator,
                            AuditfindingId = itm1.auditfindingId,
                            Compliant = itm1.finding ?? 0
                        };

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
			internalAuditSchedule.Status = 4;
			ObjectMapper.Map(input, internalAuditSchedule);
			//await _internalAuditScheduleRepository.DeleteAsync(input.Id);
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
			var parameters = new SqlParameter[] {
				new  SqlParameter("@PlanId", planId),
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};

			var data = await _storeProcedureRepository.GetStoreProcedureService("ByAudit", parameters);

			return data;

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
	}
	 
	
}