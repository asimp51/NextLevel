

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

		public InternalAuditSchedulesAppService(IRepository<AuditQuestion> auditQuestionRepository,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IRepository<User, long> userRepository, IStoreProcedureRepository storeProcedureRepository,IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository,IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IInternalAuditSchedulesExcelExporter internalAuditSchedulesExcelExporter, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository)
		{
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