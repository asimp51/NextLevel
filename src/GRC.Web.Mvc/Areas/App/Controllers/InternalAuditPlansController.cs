using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditPlans;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Dapper.Repositories;
using Abp.Domain.Repositories;
using Abp.Organizations;
using GRC.LookUps;
using GRC.Authorization.Users;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Collections.Generic;
using GRC.LookUps.Dtos;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using Abp.Authorization.Users;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlans)]
    public class InternalAuditPlansController : GRCControllerBase
    {
        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;
        private readonly IDapperRepository<InternalAuditPlan> _internalAuditPlanDapperRepository;

        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<LTAuditType, int> _lookup_ltAuditTypeRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;

        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<LTAuditType> _ltAuditTypeRepository;

        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        public InternalAuditPlansController(IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<User, long> userRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IDapperRepository<InternalAuditPlan> internalAuditPlanDapperRepository, IInternalAuditPlansAppService internalAuditPlansAppService, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<LTAuditType, int> lookup_ltAuditTypeRepository)
        {
            _internalAuditPlansAppService = internalAuditPlansAppService;
            _internalAuditPlanDapperRepository = internalAuditPlanDapperRepository;
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;
            _organizationUnitRepository = organizationUnitRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _lookup_ltAuditTypeRepository = lookup_ltAuditTypeRepository;
            _internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _ltAuditTypeRepository = ltAuditTypeRepository;
            _userRepository = userRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;

        }

        public async Task<IActionResult> Index()
        {
            //         var model = new InternalAuditPlansViewModel
            //{
            //	FilterText = ""
            //};

            var internalAuditSchedules = from o in _internalAuditScheduleRepository.GetAll()
                                         let Department = from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                          join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                                          where o.Id == o1.InternalAuditScheduleId
                                                          select o2.DisplayName
                                                          //let Criteria = from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                          //                 join o2 in _ltAuditCriteriaRepository.GetAll() on o1.Id equals o2.Id
                                                          //                 where o.Id == o1.InternalAuditScheduleId
                                                          //                 select o2.AuditCriteriaName

                                         select new GetInternalAuditScheduleForViewDto()
                                         {
                                             InternalAuditSchedule = new InternalAuditScheduleDto
                                             {
                                                 AuditType = (from o1 in _ltAuditTypeRepository.GetAll() where o1.Id == o.AuditTypeId select o1.AuditTypeName).FirstOrDefault(),
                                                 AuditLocation = o.AuditLocation,
                                                 AuditPurpose = o.AuditPurpose,
                                                 CustomerId = o.CustomerId,
                                                 Date = o.Date,
                                                 OrganizationName = o.OrganizationName,
                                                 SupplierId = o.SupplierId,
                                                 Id = o.Id
                                             },
                                             // 	 LTAuditCriteria = string.Join(", ", Criteria),
                                             OrganizationUnit = string.Join(", ", Department),

                                             //		 //LTAuditCriteria = new LTAuditCriteriaDto
                                             //		 //{
                                             //		 // AuditCriteriaName = (from o1 in _ltAuditCriteriaRepository.GetAll() where (o1.Id == o2.LTAuditCriteriaId) select o1.AuditCriteriaName).FirstOrDefault()
                                             //		 //},
                                             //		 //OrganizationUnit = new OrganizationUnitDto
                                             //		 //{
                                             //		 // DisplayName = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o1.Id select o1.DisplayName).FirstOrDefault()
                                             //		 //}

                                         };



            return View(internalAuditSchedules.ToList());
        }

        [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlans_Create, AppPermissions.Pages_InternalAuditPlans_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id, int? InternalAuditScheduleId)
        {
            GetInternalAuditPlanForEditOutput getInternalAuditPlanForEditOutput;
            GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput = null;
            List<OrganizationUnit> OrganizationUnits = null;
            List<LTAuditCriteriaLTAuditTypeLookupTableDto> AuditCriterias = null;
            List<long> MemberedOrganizationUnits = null;
            List<int> MemberedAuditCriteria = null;
            List<User> Auditor = null;
            List<User> AuditTeam = null;
            if (id.HasValue)
            {
                getInternalAuditPlanForEditOutput = await _internalAuditPlansAppService.GetInternalAuditPlanForEdit(new EntityDto { Id = (int)id });
            }
            else
            {

                getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)InternalAuditScheduleId });
                OrganizationUnits = _organizationUnitRepository.GetAllList();
                AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
                                  join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
                                  where o1.AuditTypeName == "Internal Audit"
                                  select new LTAuditCriteriaLTAuditTypeLookupTableDto
                                  {
                                      Id = o.Id,
                                      DisplayName = o.AuditCriteriaName

                                  }).ToList();

                MemberedAuditCriteria = (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                         where o.InternalAuditScheduleId == InternalAuditScheduleId
                                         select o.LTAuditCriteriaId).ToList();

                MemberedOrganizationUnits = (from o in _internalAuditScheduleDepartmentsRepository.GetAll()
                                             where o.InternalAuditScheduleId == InternalAuditScheduleId
                                             select o.OrganizationUnitId).ToList();
                Auditor = _userRepository.GetAllList();
                                         
                AuditTeam = _userRepository.GetAllList();
                //   var  getInternalAuditSchduleForEditOutput = await _internalAuditPlanDapperRepository.QueryAsync($"SELECT Id FROM internalauditplans  WHERE InternalAuditScheduleId = @InternalAuditScheduleId", new { InternalAuditScheduleId = InternalAuditScheduleId });

                getInternalAuditPlanForEditOutput = new GetInternalAuditPlanForEditOutput
                {
                    InternalAuditPlan = new CreateOrEditInternalAuditPlanDto()
                };
                //	getInternalAuditPlanForEditOutput.InternalAuditPlan.EndTime = DateTime.Now;
                //	getInternalAuditPlanForEditOutput.InternalAuditPlan.StartDate = DateTime.Now;
                //	getInternalAuditPlanForEditOutput.InternalAuditPlan.StartTime = DateTime.Now;
            }
            //var viewModel = new CreateOrEditInternalAuditScheduleViewModel()
            //{
            //    InternalAuditSchedule = getInternalAuditScheduleForEditOutput.InternalAuditSchedule,
            //    AllOrganizationUnits = OrganizationUnits,
            //    AuditCriteria = AuditCriterias,
            //    MemberedOrganizationUnits = MemberedOrganizationUnits,
            //    MemberedAuditCriteria = MemberedAuditCriteria

            //};
           var viewModel = new CreateOrEditInternalAuditPlanViewModel()
           {
               InternalAuditPlan = getInternalAuditPlanForEditOutput.InternalAuditPlan,
               InternalAuditSchedule = getInternalAuditScheduleForEditOutput.InternalAuditSchedule,
               AllOrganizationUnits = OrganizationUnits,
               AuditCriteria = AuditCriterias,
               MemberedOrganizationUnits = MemberedOrganizationUnits,
               MemberedAuditCriteria = MemberedAuditCriteria,
               Auditor= Auditor,
               AuditTeam= AuditTeam
           };

            return View(viewModel);
        }


        //public async Task<PartialViewResult> GetAuditPlanActivityModel(int? id,int? activityid)
        //{
        //    GetInternalAuditPlanForEditOutput getInternalAuditPlanForEditOutput;
        //    List<User> Auditor = null;
        //    List<User> AuditTeam = null;
        //    List<long> MemberedAuditor = null;
        //    List<long> MemberedAuditTeam = null;
        //    if (id.HasValue)
        //    {
        //        getInternalAuditPlanForEditOutput = await _internalAuditPlansAppService.GetInternalAuditPlanForEdit(new EntityDto { Id = (int)id });
        //        Auditor = _userRepository.GetAllList();
        //        AuditTeam = _userRepository.GetAllList();

        //        MemberedAuditor = (from o in _internalAuditPlanAuditorRepository.GetAll()
        //                           where o.InternalAuditPlanId == id
        //                           select o.AuditorId).ToList();

        //        MemberedAuditTeam = (from o in _internalAuditPlanAuditTeamRepository.GetAll()
        //                             where o.InternalAuditPlanId == id
        //                             select o.AuditTeamId).ToList();
        //    }
        //    else
        //    {

        //        getInternalAuditPlanForEditOutput = new GetInternalAuditPlanForEditOutput
        //        {
        //            InternalAuditPlan = new CreateOrEditInternalAuditPlanDto()
        //        };
        //        Auditor = _userRepository.GetAllList();
        //        AuditTeam = _userRepository.GetAllList();


        //        //   var  getInternalAuditSchduleForEditOutput = await _internalAuditPlanDapperRepository.QueryAsync($"SELECT Id FROM internalauditplans  WHERE InternalAuditScheduleId = @InternalAuditScheduleId", new { InternalAuditScheduleId = InternalAuditScheduleId });

        //        //    getInternalAuditPlanForEditOutput = new GetInternalAuditPlanForEditOutput{
        //        //		InternalAuditPlan = new CreateOrEditInternalAuditPlanDto()
        //        //	};

        //        //  getInternalAuditPlanForEditOutput.InternalAuditPlan.EndTime = DateTime.Now;
        //        //getInternalAuditPlanForEditOutput.InternalAuditPlan.StartTime = DateTime.Now;
        //    }

        //    var viewModel = new CreateOrEditInternalAuditPlanViewModel()
        //    {
        //        InternalAuditPlan = getInternalAuditPlanForEditOutput.InternalAuditPlan,
        //        Auditor = Auditor,
        //        AuditTeam = AuditTeam,
        //        MemberedAuditor = MemberedAuditor,
        //        MemberedAuditTeam = MemberedAuditTeam,
        //    };
        //    //var getInternalAuditPlanForViewDto = await _internalAuditPlansAppService.GetInternalAuditPlanForView(id);

        //    //var model = new InternalAuditPlanViewModel()
        //    //{
        //    //    InternalAuditPlan = getInternalAuditPlanForViewDto.InternalAuditPlan
        //    //    ,
        //    //    InternalAuditScheduleOrganizationName = getInternalAuditPlanForViewDto.InternalAuditScheduleOrganizationName

        //    //};

        //    return PartialView("_GetAuditPlanModel", viewModel);
        //}

        public async Task<ActionResult> ViewInternalAuditPlan(int id)
        {
            var getInternalAuditPlanForViewDto = await _internalAuditPlansAppService.GetInternalAuditPlanForView(id);

            var model = new InternalAuditPlanViewModel()
            {
                InternalAuditPlan = getInternalAuditPlanForViewDto.InternalAuditPlan
            };

            return View(model);
        }


    }
}