using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Organizations;
using GRC.LookUps;
using Abp.Domain.Repositories;
using Abp.Organizations;
using System.Collections.Generic;
using GRC.LookUps.Dtos;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.Authorization.Users;
using Abp.Authorization.Users;
using GRC.Authorization.Roles;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules)]
    public class InternalAuditSchedulesController : GRCControllerBase
    {
		//private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
		//private readonly IOrganizationUnitAppService  _organizationUnitAppService;
		//private readonly IInternalAuditScheduleDepartmentsesAppService _internalAuditScheduleDepartmentsesAppService;
		//private readonly ILTAuditCriteriasAppService _ltAuditCriteriasAppService;
		//private readonly ILTAuditTypesAppService _ltAuditTypesAppService;
		//private readonly IInternalAuditScheduleAuditCriteriasesAppService _internalAuditScheduleAuditCriteriasesAppService;


		//public InternalAuditSchedulesController(IInternalAuditScheduleAuditCriteriasesAppService internalAuditScheduleAuditCriteriasesAppService, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IOrganizationUnitAppService organizationUnitAppService, IInternalAuditScheduleDepartmentsesAppService internalAuditScheduleDepartmentsesAppService, ILTAuditTypesAppService ltAuditTypesAppService, ILTAuditCriteriasAppService ltAuditCriteriasAppService)
		//{
		//	_internalAuditSchedulesAppService = internalAuditSchedulesAppService;
		//	_organizationUnitAppService = organizationUnitAppService;
		//	_internalAuditScheduleDepartmentsesAppService = internalAuditScheduleDepartmentsesAppService;
		//	_ltAuditCriteriasAppService = ltAuditCriteriasAppService;
		//	_ltAuditTypesAppService = ltAuditTypesAppService;
		//	_internalAuditScheduleAuditCriteriasesAppService = internalAuditScheduleAuditCriteriasesAppService;

		//}

		private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
		private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
		private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
		private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
		private readonly IRepository<LTAuditType, int> _lookup_ltAuditTypeRepository;
		private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
		private readonly IRepository<User, long> _userRepository;
		private readonly IRepository<UserRole, long> _userRoleRepository;
		private readonly IRepository<Role> _roleRepository;

		public InternalAuditSchedulesController(IRepository<Role> roleRepository,IRepository<UserRole, long> userRoleRepository,IRepository<User, long> userRepository,IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriaRepository, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<LTAuditType, int> lookup_ltAuditTypeRepository)
		{
			_internalAuditSchedulesAppService = internalAuditSchedulesAppService;
			_organizationUnitRepository = organizationUnitRepository;
			_internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentRepository;
			_ltAuditCriteriaRepository = ltAuditCriteriaRepository;
			_lookup_ltAuditTypeRepository = lookup_ltAuditTypeRepository;
			_internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriaRepository;
			_userRepository = userRepository;
			_userRoleRepository = userRoleRepository;
			_roleRepository = roleRepository;
		}
		public async Task<ActionResult> Index(GetAllInternalAuditSchedulesInput input)
        {


			var filteredInternalAuditSchedules = await _internalAuditSchedulesAppService.GetAll(input);
			ViewBag.Auditor = false;
			var AuditorRole = (from u in _userRepository.GetAllList()
                               join ur in _userRoleRepository.GetAllList() on u.Id equals ur.UserId
                               join r in _roleRepository.GetAllList() on ur.RoleId equals r.Id
                               where (r.Name == "Auditor" || r.Name== "Management Representative") && u.Id == AbpSession.UserId
                               select u).FirstOrDefault();
            if (AuditorRole != null)
            {
				ViewBag.Auditor = true;


			}

            return View(filteredInternalAuditSchedules);
			
		}

		public ActionResult Setup()
		{

			var model = new InternalAuditSchedulesViewModel
			{
				FilterText = ""
			};

			return View(model);
		}

		[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create, AppPermissions.Pages_InternalAuditSchedules_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
			GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput;

			if (id.HasValue){
				getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)id });
			
			}
				else {
				getInternalAuditScheduleForEditOutput = new GetInternalAuditScheduleForEditOutput
				{
					InternalAuditSchedule = new CreateOrEditInternalAuditScheduleDto()
				};
			

				getInternalAuditScheduleForEditOutput.InternalAuditSchedule.Date = DateTime.Now;
			}

			var viewModel = new CreateOrEditInternalAuditScheduleViewModel()
			{
				InternalAuditSchedule = getInternalAuditScheduleForEditOutput.InternalAuditSchedule,
				AuditType= getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId==0 ? 1 : getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId,

			};

			return View(viewModel);
			}


		[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create, AppPermissions.Pages_InternalAuditSchedules_Edit)]
		public async Task<PartialViewResult> CreateOrEditByAudit(int? id,int auditTypeId)
		{
			GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput;
			List<OrganizationUnit> OrganizationUnits = null;
			List<LTAuditCriteriaLTAuditTypeLookupTableDto> AuditCriterias = null;
			List<long> MemberedOrganizationUnits = null;
			List<int> MemberedAuditCriteria = null;
			if (id.HasValue)
			{
				getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)id });
				OrganizationUnits = _organizationUnitRepository.GetAllList();
				AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
								//  join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
								  where o.LTAuditTypeId== auditTypeId
								  select new LTAuditCriteriaLTAuditTypeLookupTableDto
								  {
									  Id = o.Id,
									  DisplayName = o.AuditCriteriaName

								  }).ToList();

				MemberedAuditCriteria = (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
										 where o.InternalAuditScheduleId == id
										 select o.LTAuditCriteriaId).ToList();

				MemberedOrganizationUnits = (from o in _internalAuditScheduleDepartmentsRepository.GetAll()
											 where o.InternalAuditScheduleId == id
											 select o.OrganizationUnitId).ToList();
			}
			else
			{
				getInternalAuditScheduleForEditOutput = new GetInternalAuditScheduleForEditOutput
				{
					InternalAuditSchedule = new CreateOrEditInternalAuditScheduleDto()
				};
				OrganizationUnits = _organizationUnitRepository.GetAllList();
				AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
									  //  join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
								  where o.LTAuditTypeId == auditTypeId
								  select new LTAuditCriteriaLTAuditTypeLookupTableDto
								  {
									  Id = o.Id,
									  DisplayName = o.AuditCriteriaName

								  }).ToList();

				getInternalAuditScheduleForEditOutput.InternalAuditSchedule.Date = DateTime.Now;
			}

			var viewModel = new CreateOrEditInternalAuditScheduleViewModel()
			{
				InternalAuditSchedule = getInternalAuditScheduleForEditOutput.InternalAuditSchedule,
				AllOrganizationUnits = OrganizationUnits,
				AuditCriteria = AuditCriterias,
				MemberedOrganizationUnits = MemberedOrganizationUnits,
				MemberedAuditCriteria = MemberedAuditCriteria,
				AuditType = getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId == 0 ? auditTypeId : getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId,

			};

			return PartialView("_CreateOrEditByAudit", viewModel);
		}

		[HttpPost]
		public async Task<ViewComponentResult> GetSignature()
		{

			return ViewComponent("UserSignature");
		}
		[HttpPost]
		public async Task<ActionResult> GetReport(int? auditPlanid,int Ischart,int Type,bool IsReport=false)
		{
			ViewBag.Id = auditPlanid;
			ViewBag.Ischart = Ischart;
			ViewBag.Type = Type;
			ViewBag.IsReport = IsReport;
			return PartialView("_GetReport");
		}


		
		[HttpPost]
		public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId)
		{

			return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = 5 });
		}


		[HttpPost]
		public async Task<ViewComponentResult> GetStatsVC()
		{

			return ViewComponent("AuditStats");
		}

		public async Task<ActionResult> ViewInternalAuditSchedule(int id)
        {
			var getInternalAuditScheduleForViewDto = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForView(id);

            var model = new InternalAuditScheduleViewModel()
            {
                InternalAuditSchedule = getInternalAuditScheduleForViewDto.InternalAuditSchedule
            };

            return View(model);
        }

		[HttpPost]
		public async Task<ViewComponentResult> GetNewChart(int? PlanId,int? id,int Type)
		{


			return ViewComponent("BySubClause", new { auditPlanId= PlanId, ClauseId= id,Type= Type });
		}
	}
}