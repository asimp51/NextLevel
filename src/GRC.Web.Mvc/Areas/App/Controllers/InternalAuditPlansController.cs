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
using GRC.QMS.App.InternalAudit;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Web.Areas.App.Models.ChecklistDetails;
using GRC.Web.Areas.App.Models.AuditQuestions;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.QMS.InternalAudit.Question;
using GRC.Authorization.Roles;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Abp.Domain.Uow;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using Abp.UI;
using Microsoft.AspNetCore.Mvc.Rendering;
using ChartJSCore.Models;
using DocumentFormat.OpenXml.Bibliography;
using OpenXmlPowerTools;
using GRC.MRM;
using Microsoft.CodeAnalysis;
using Org.BouncyCastle.Pkcs;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class InternalAuditPlansController : GRCControllerBase
    {
        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;
        private readonly IManagementReviewsAppService _managementReviewsAppService;

        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<LTAuditType, int> _lookup_ltAuditTypeRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
        private readonly IPerRequestSessionCache _sessionCache;

        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly UserManager _userManager;

        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<InternalAuditActivityAuditTeam> _internalAuditActivityAuditTeamRepository;

        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;

        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        private readonly IRepository<InternalAuditActivityDepartment> _internalAuditActivityDepartmentRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;

        public InternalAuditPlansController(IRepository<AuditFinding> auditFindingRepository,UserManager userManager, IRepository<InternalAuditActivityDepartment> internalAuditActivityDepartmentRepository, IRepository<InternalAuditActivity> internalAuditActivityRepository, IRepository<InternalAuditActivityAuditTeam> internalAuditActivityAuditTeamRepository, IPerRequestSessionCache sessionCache, IUnitOfWorkManager unitOfWorkManager, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ManagementSystemType> managementSystemTypeRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<User, long> userRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, IInternalAuditPlansAppService internalAuditPlansAppService, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<LTAuditType, int> lookup_ltAuditTypeRepository, IManagementReviewsAppService managementReviewsAppService)
        {
            _auditFindingRepository = auditFindingRepository;
            _userManager = userManager;
            _internalAuditPlansAppService = internalAuditPlansAppService;
            _internalAuditPlanRepository = internalAuditPlanRepository;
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
            _checklistMastersRepository = checklistMastersRepository;
            _managementSystemTypeRepository = managementSystemTypeRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistDetailRepository = checklistDetailRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _organizationProcessRepository = organizationProcessRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _sessionCache = sessionCache;
            _internalAuditActivityAuditTeamRepository = internalAuditActivityAuditTeamRepository;
            _internalAuditActivityRepository = internalAuditActivityRepository;
            _internalAuditActivityDepartmentRepository = internalAuditActivityDepartmentRepository;
            _managementReviewsAppService = managementReviewsAppService;

        }

        public ActionResult Index()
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
                                         let Criteria = from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                        join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                                        where o.Id == o1.InternalAuditScheduleId
                                                        select o2.AuditCriteriaName
                                         let InternalAuditPlans = _internalAuditPlanRepository.GetAll().Where(c => c.InternalAuditScheduleId == o.Id).Select(c => c.Id.ToString())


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
                                             AuditCriteria = string.Join(", ", Criteria),
                                             OrganizationUnit = string.Join(", ", Department),
                                             //    InternalAuditPlan = string.Join(", ", InternalAuditPlans),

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

        public async Task<ActionResult> CreateOrEdit(int? id, int? InternalAuditScheduleId)
        {

            //var AuditorRole = (from u in _userRepository.GetAllList()
            //          join ur in _userRoleRepository.GetAllList() on u.Id equals ur.UserId
            //          join r in _roleRepository.GetAllList() on ur.RoleId equals r.Id
            //          where r.Name == "Auditor" && u.Id==AbpSession.UserId
            //          select u).FirstOrDefault();
            //if(AuditorRole == null)
            //{
            //    throw new UserFriendlyException(L("OnlyAnAutorizedAuditorsCanAccess"));

            //}

            GetInternalAuditPlanForEditOutput getInternalAuditPlanForEditOutput;
            GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput = null;
            List<InternalAuditActivityDto> getInternalAuditActivityForEditOutput = null;
            string MemberedOrganizationUnits = null;
            string MemberedAuditCriteria = null;
            long? MemberedAuditor = null;
            List<long> MemberedAuditTeam = null;
            IEnumerable<SelectListItem> Auditor = null;
            List<User> AuditTeam = null;
            if (id.HasValue)
            {
                getInternalAuditPlanForEditOutput = await _internalAuditPlansAppService.GetInternalAuditPlanForEdit(new EntityDto { Id = (int)id });
                getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)getInternalAuditPlanForEditOutput.InternalAuditPlan.InternalAuditScheduleId });

                //IEnumerable<IGrouping<DateTime, int>> query = (from p in _internalAuditPlanRepository.GetAll()
                //                                       join a in _internalAuditActivityRepository.GetAll() on p.Id equals a.InternalAuditPlanId
                //                                         where a.InternalAuditPlanId == id
                //                                         select a).ToList().GroupBy(pet => pet.DayDate, pet => pet.Id);
                ////foreach (var itm in getInternalAuditActivityForEditOutput1)
                ////{
                ////    InternalAuditActivityDtoNew activity = new InternalAuditActivityDtoNew();
                ////    activity.InternalAuditActivityDto = new List<InternalAuditActivityDto>();
                ////    activity.DayDate = itm.Key;
                ////    //foreach (var itm1 in itm)
                ////    //{
                ////    //    InternalAuditActivityDto activity1 = new InternalAuditActivityDto();
                ////    //    activity1.Id = itm1.Id;
                ////    //    activity1.StartTime = itm1.StartTime;
                ////    //    activity1.EndTime = itm1.EndTime;
                ////    //    activity1.Description = itm1.Description;
                ////    //    activity.InternalAuditActivityDto.Add(activity1);
                ////    //}
                ////    getInternalAuditActivityForEditOutput.Add(activity);
                //// }
                //    OrganizationUnits = _organizationUnitRepository.GetAllList();
                //AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
                //                 // join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
                //                  where o.LTAuditTypeId == getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId
                //                  select new LTAuditCriteriaLTAuditTypeLookupTableDto
                //                  {
                //                      Id = o.Id,
                //                      DisplayName = o.AuditCriteriaName

                //                  }).ToList();

                MemberedAuditCriteria = String.Join(",", (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                          join ac in _ltAuditCriteriaRepository.GetAll() on o.LTAuditCriteriaId equals ac.Id
                                                          where o.InternalAuditScheduleId == InternalAuditScheduleId
                                                          select ac.AuditCriteriaName).ToList());

                MemberedOrganizationUnits = String.Join(",", (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                              join ou in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals ou.Id
                                                              where o1.InternalAuditScheduleId == InternalAuditScheduleId
                                                              select ou.DisplayName).ToList());
                MemberedAuditor = (from o in _internalAuditPlanAuditorRepository.GetAll()
                                   where o.InternalAuditPlanId == id
                                   select (long)o.AuditorId).FirstOrDefault();

                MemberedAuditTeam = (from o in _internalAuditPlanAuditTeamRepository.GetAll()
                                     where o.InternalAuditPlanId == id
                                     select (long)o.AuditTeamId).ToList();
                //Auditor = (from user in _userRepository.GetAll()
                //           join ur in _userRoleRepository.GetAll() on user.Id equals ur.UserId
                //           join r in _roleRepository.GetAll() on ur.RoleId equals r.Id
                //           where r.Name== StaticRoleNames.Tenants.Auditor
                //           select new SelectListItem
                //           {
                //               Value = user.Id.ToString(),
                //               Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                //           });




                // AuditTeam = _userRepository.GetAllList();
            }
            else
            {

                getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)InternalAuditScheduleId });
                //OrganizationUnits = _organizationUnitRepository.GetAllList();
                //AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
                //                 // join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
                //                  where o.LTAuditTypeId == getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId
                //                  select new LTAuditCriteriaLTAuditTypeLookupTableDto
                //                  {
                //                      Id = o.Id,
                //                      DisplayName = o.AuditCriteriaName

                //                  }).ToList();

                MemberedAuditCriteria = String.Join(",", (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                          join ac in _ltAuditCriteriaRepository.GetAll() on o.LTAuditCriteriaId equals ac.Id
                                                          where o.InternalAuditScheduleId == InternalAuditScheduleId
                                                          select ac.AuditCriteriaName).ToList());

                MemberedOrganizationUnits = String.Join(",", (from o in _internalAuditScheduleDepartmentsRepository.GetAll()
                                                              join ou in _organizationUnitRepository.GetAll() on o.OrganizationUnitId equals ou.Id
                                                              where o.InternalAuditScheduleId == InternalAuditScheduleId
                                                              select ou.DisplayName).ToList());
                //  AuditTeam = _userRepository.GetAllList();
                //   var  getInternalAuditSchduleForEditOutput = await _internalAuditPlanDapperRepository.QueryAsync($"SELECT Id FROM internalauditplans  WHERE InternalAuditScheduleId = @InternalAuditScheduleId", new { InternalAuditScheduleId = InternalAuditScheduleId });

                getInternalAuditPlanForEditOutput = new GetInternalAuditPlanForEditOutput
                {
                    InternalAuditPlan = new CreateOrEditInternalAuditPlanDto()
                };
                //	getInternalAuditPlanForEditOutput.InternalAuditPlan.EndTime = DateTime.Now;
                //	getInternalAuditPlanForEditOutput.InternalAuditPlan.StartDate = DateTime.Now;
                //	getInternalAuditPlanForEditOutput.InternalAuditPlan.EndDate = DateTime.Now;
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
                MemberedOrganizationUnits = MemberedOrganizationUnits,
                MemberedAuditCriteria = MemberedAuditCriteria,
                Auditor = await _internalAuditPlansAppService.Auditor(),
                AuditTeam = AuditTeam,
                MemberedAuditor = MemberedAuditor,
                MemberedAuditTeam = MemberedAuditTeam,
                InterAuditPlanActivity = getInternalAuditActivityForEditOutput

            };

            return View(viewModel);
        }

        public async Task<ActionResult> GetPlan(int id)
        {

            var data = (from a in _internalAuditActivityRepository.GetAll()

                        let Department = (from ad in _internalAuditActivityDepartmentRepository.GetAll()
                                          join ou in _organizationUnitRepository.GetAll() on ad.OrganizationUnitId equals ou.Id
                                          where ad.InternalAuditActivityId == a.Id
                                          select ou.DisplayName).ToList()

                        let Team = ObjectMapper.Map<List<UserListDto>>((from o1 in _internalAuditActivityAuditTeamRepository.GetAll()
                                                                        join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                                                                        where o1.InternalAuditActivityId == a.Id
                                                                        select o2).ToList())
                        where a.InternalAuditPlanId == id
                        select new InternalAuditActivityDto
                        {
                            StartTime = a.StartTime,
                            EndTime = a.EndTime,
                            Description = a.Description,
                            TeamDetailName = Team,
                            DepartmentName = string.Join(", ", Department),
                            DayDate = a.DayDate
                        })
                                                                    .OrderBy(a => a.DayDate)
                  .ThenBy(a => a.StartTime)
                  .ThenBy(a => a.EndTime).ToList();
            var internalAuditSchedules = (from o in _internalAuditScheduleRepository.GetAll()
                                          join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                                          from ia in ps1.DefaultIfEmpty()


                                          let InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia)
                                          where ia.Id == id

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


                                          }).FirstOrDefault();
            internalAuditSchedules.AuditCriteria = string.Join(", ", GetCriteria(internalAuditSchedules.InternalAuditSchedule.Id).Result);
            internalAuditSchedules.OrganizationUnit = string.Join(", ", GetDepartments(internalAuditSchedules.InternalAuditSchedule.Id).Result);
            internalAuditSchedules.Auditor = GetAuditors(id).Result;
            internalAuditSchedules.AuditTeam = GetAuditTeams(id).Result;
          //  internalAuditSchedules.LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync();
            ViewData["Detail"] = internalAuditSchedules;
            var userList = await _userManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.ManagementRepresentative);

            // Check if the list is empty  
            if (userList == null || !userList.Any())
            {
                ViewBag.MR = ""; // Handle the case where the list is empty  
            }
            else
            {
                // Create a comma-separated string of full names  
                ViewBag.MR = string.Join(", ", userList.Select(user => user.FullName));
            }


            return PartialView("_GetPlan", data.ToList());
        }



        public async Task<ActionResult> SendNotification(int id)
        {

            var data = (from s in _internalAuditScheduleRepository.GetAll()
                        join p in _internalAuditPlanRepository.GetAll() on s.Id equals p.InternalAuditScheduleId
                        where p.Id == id
                        select s).FirstOrDefault();
            data.Status = (int)GRC.Status.ModuleStatusNames.Audit.PlannedNotified;
            await _internalAuditScheduleRepository.UpdateAsync(data);
            //  return ViewComponent("SendNotification", new { MasterRecordId = id ,ModuleId=GRC.Status.ModuleStatusNames.ChatModuleName.InternalAuditPlan }) ;
            return Json(true);
        }


        [HttpPost]
        public async Task<ViewComponentResult> GetDays(DateTime Startdate, DateTime Enddate, int? planId)
        {


            return ViewComponent("DayActivity", new { Startdate = Startdate, Enddate = Enddate, planId = planId });
        }




        public async Task<ActionResult> ViewInternalAuditPlan(int id)
        {
            var getInternalAuditPlanForViewDto = await _internalAuditPlansAppService.GetInternalAuditPlanForView(id);

            var model = new InternalAuditPlanViewModel()
            {
                InternalAuditPlan = getInternalAuditPlanForViewDto.InternalAuditPlan
            };

            return View(model);
        }

        public async Task<JsonResult> AuditChecklistChecking(int AuditTypeId)
        {
            var model = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                         where acId.InternalAuditPlanId == AuditTypeId
                         select acId).FirstOrDefault();

            return Json(model);
        }
        [HttpPost]
        public async Task<ViewComponentResult> GetSignature(int userId)
        {

            return ViewComponent("UserSignature", new { Id = userId });
        }
        public JsonResult IsFinish(int AuditTypeId, bool IsProcess)
        {
            int CLQ = 0;
            int AQ = 0;
            bool isFinish = false;
            if (!IsProcess)
            {
                CLQ = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                       join cld in _checklistDetailRepository.GetAll() on acId.ChecklistId equals cld.Id
                       join clm in _checklistMastersRepository.GetAll() on cld.Id equals clm.ChecklistDetailId
                       join cls in _checklistSubClauseRepository.GetAll() on clm.Id equals cls.ChecklistMasterId
                       join clq in _checklistQuestionRepository.GetAll() on cls.Id equals clq.ChecklistSubClauseId
                       where acId.InternalAuditPlanId == AuditTypeId
                       select clq).Count();
                AQ = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                      join aq in _auditQuestionRepository.GetAll() on acId.Id equals aq.InternalAuditPlanChecklistId
                      where acId.InternalAuditPlanId == AuditTypeId
                      select aq).Count();
            }
            else
            {
                var data = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                       join cld in _checklistDetailRepository.GetAll() on acId.ChecklistId equals cld.Id
                       join clm in _checklistMastersRepository.GetAll() on cld.Id equals clm.ChecklistDetailId
                       join cls in _checklistSubClauseRepository.GetAll() on clm.Id equals cls.ChecklistMasterId
                       join clq in _checklistQuestionRepository.GetAll() on cls.Id equals clq.ChecklistSubClauseId
                       join clr in _checklistQuestionOrganizationProcessRepository.GetAll() on clq.Id equals clr.ChecklistQuestionId
                       where acId.InternalAuditPlanId == AuditTypeId
                       select new { acId, clr }).ToList();
                // Step 2: Apply the Processes filter in-memory  
                CLQ = data.Where(x => x.acId.Processes == null ||
                                             x.acId.Processes.Split(',').Select(int.Parse).Contains(x.clr.OrganizationProcessId)).Count();

                var data2 = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                             join aq in _auditQuestionRepository.GetAll() on acId.Id equals aq.InternalAuditPlanChecklistId
                             where acId.InternalAuditPlanId == AuditTypeId && aq.OrganizationProessId != null
                             select new { acId, aq }).ToList();

                // Step 2: Apply the Processes filter in-memory  
                 AQ = data2.Where(x => x.acId.Processes == null ||
                               x.acId.Processes.Split(',').Select(int.Parse).ToList().Contains((int)x.aq.OrganizationProessId)).Count();

                //AQ = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                //      join aq in _auditQuestionRepository.GetAll() on acId.Id equals aq.InternalAuditPlanChecklistId
                //      where acId.InternalAuditPlanId == AuditTypeId && aq.OrganizationProessId != null
                //      select aq).Count();


            }
            if (CLQ == AQ)
            {
                isFinish = true;
            }
            return Json(new { CLQ = CLQ, AQ = AQ, isFinish = isFinish });
        }

        public async Task<ActionResult> ViewAuditPlanChecklistModel(int? checklistId, int chklistType, string Title, string Description)
        {


            ViewBag.chklistType = chklistType;
            ViewBag.Title = Title;
            ViewBag.Description = Description;

            if (chklistType == 1)
            {
                List<ChecklistQuestionDto> ChecklistQuestions = new List<ChecklistQuestionDto>();
                List<ChecklistSubClauseDto> ChecklistSubClauses = new List<ChecklistSubClauseDto>();

                //var data = (from cld in _checklistDetailRepository.GetAll()
                //               .Include(c => c.ChecklistMasters)
                //               .ThenInclude(d => d.ChecklistSubClauses)
                //               .ThenInclude(e => e.ChecklistQuestions)
                //            where cld.Id == checklistId.Value 
                //            select cld).ToList();
                //ViewBag.Data = data;

                var data = (from cld in _checklistDetailRepository.GetAll()
                            join cm in _checklistMastersRepository.GetAll() on cld.Id equals cm.ChecklistDetailId //into ps1
                                                                                                                  //   from cm in ps1.DefaultIfEmpty()
                            join sl in _checklistSubClauseRepository.GetAll() on cm.Id equals sl.ChecklistMasterId // into ps2
                                                                                                                   //   from sl in ps2.DefaultIfEmpty()
                            join ql in _checklistQuestionRepository.GetAll() on sl.Id equals ql.ChecklistSubClauseId //into ps4
                                                                                                                     //    from ql in ps4.DefaultIfEmpty()
                            where cld.Id == checklistId.Value && ql.IsClauseQuestion == true
                            group new { cm, sl } by new { checklistid = cm.ChecklistDetailId, checkquesId = ql.Id, checklistsubId = sl.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause } into grp
                            orderby grp.Key.checkquesId
                            select new
                            {
                                Count = grp.Count(),
                                Name = grp.Key.checklistclause,
                                Id = grp.Key.checllistid,
                                checkquesId = grp.Key.checkquesId,
                                Question = grp.Key.question,
                                SubName = grp.Key.checklistsub,
                                SubId = grp.Key.checklistsubId
                            }
                                    ).ToList();

                var data20 = data.GroupBy(c => new { c.Id, c.Name }).ToList();

                List<Masters> Ar = new List<Masters>();

                foreach (var itm in data20)
                {

                    Masters Ars = new Masters();
                    List<Clauses> S = new List<Clauses>();

                    Ars.MasterName = itm.Key.Name;
                    Ars.MasterId = itm.Key.Id;
                    var data21 = itm.GroupBy(c => new { c.SubName, c.SubId });

                    foreach (var itm1 in data21)
                    {
                        Clauses S1 = new Clauses();
                        List<Ques> Q3 = new List<Ques>();


                        S1.ClauseName = itm1.Key.SubName;
                        S1.ClauseId = itm1.Key.SubId;
                        S.Add(S1);
                        foreach (var itm2 in itm1)
                        {
                            Ques Q2 = new Ques();
                            Q2.QId = itm2.checkquesId;
                            Q2.Question = itm2.Question;
                            Q3.Add(Q2);
                        }

                        S1.Questions = new List<Ques>();

                        S1.Questions.AddRange(Q3);

                    }
                    Ars.Clauses = new List<Clauses>();
                    Ars.Clauses.AddRange(S);
                    Ar.Add(Ars);
                }

                ViewData["Data"] = Ar;

            }
            else
            {
                List<ChecklistQuestionDto> ChecklistQuestions = new List<ChecklistQuestionDto>();
                List<ChecklistSubClauseDto> ChecklistSubClauses = new List<ChecklistSubClauseDto>();


                var OP = (from op in _organizationProcessRepository.GetAll()
                          join clqp in _checklistQuestionOrganizationProcessRepository.GetAll() on op.Id equals clqp.OrganizationProcessId into ps3
                          from clqp in ps3.DefaultIfEmpty()
                          join ql in _checklistQuestionRepository.GetAll() on clqp.ChecklistQuestionId equals ql.Id into ps4
                          from ql in ps4.DefaultIfEmpty()
                          join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id into ps2
                          from sl in ps2.DefaultIfEmpty()
                          join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id into ps1
                          from cm in ps1.DefaultIfEmpty()

                          where cm.ChecklistDetailId == checklistId.Value
                          group new { cm, sl, clqp, op } by new { checklistid = cm.ChecklistDetailId, checkquesId = ql.Id, organizationP = op.OrganizationProcessName, organiId = op.Id, checklistsubId = sl.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause } into grp
                          orderby grp.Key.organiId

                          select new
                          {
                              Count = grp.Count(),
                              Name = grp.Key.checklistclause,
                              Id = grp.Key.checllistid,
                              checkquesId = grp.Key.checkquesId,
                              Opid = grp.Key.organiId,
                              OrganizationProcess = grp.Key.organizationP,
                              Question = grp.Key.question,
                              SubName = grp.Key.checklistsub,
                              SubId = grp.Key.checklistsubId
                          }
                                    ).ToList();


                var data20 = OP.GroupBy(c => new { c.OrganizationProcess, c.Opid }).ToList();
                //  var data21 = OP.GroupBy(c => new { c.SubId, c.SubName }).ToList();

                List<OrganizationP> Ar = new List<OrganizationP>();


                foreach (var itm in data20)
                {

                    OrganizationP Ars = new OrganizationP();
                    List<Clauses> S = new List<Clauses>();

                    Ars.ProcssName = itm.Key.OrganizationProcess;
                    Ars.ProcessId = itm.Key.Opid;
                    var data21 = itm.GroupBy(c => new { c.SubName, c.SubId });

                    foreach (var itm1 in data21)
                    {
                        Clauses S1 = new Clauses();
                        List<Ques> Q3 = new List<Ques>();


                        S1.ClauseName = itm1.Key.SubName;
                        S1.ClauseId = itm1.Key.SubId;
                        S.Add(S1);
                        foreach (var itm2 in itm1)
                        {
                            Ques Q2 = new Ques();
                            Q2.QId = itm2.checkquesId;
                            Q2.Question = itm2.Question;
                            Q3.Add(Q2);
                        }

                        S1.Questions = new List<Ques>();

                        S1.Questions.AddRange(Q3);

                    }
                    Ars.SubClause = new List<Clauses>();
                    Ars.SubClause.AddRange(S);
                    Ar.Add(Ars);
                }

                ViewData["Data"] = Ar;
                //  TempData["Data"] = Ar.ToList();


            }


            return PartialView("_ViewAuditPlanChecklistModel");
        }

        public async Task<ActionResult> GetProcecces(int? checklistId, int chklistType, string Title, string Description)
        {


            ViewBag.chklistType = chklistType;
            ViewBag.Title = Title;
            ViewBag.Description = Description;

            var OP = (from op in _organizationProcessRepository.GetAll()
                      join clqp in _checklistQuestionOrganizationProcessRepository.GetAll() on op.Id equals clqp.OrganizationProcessId into ps3
                      from clqp in ps3.DefaultIfEmpty()
                      join ql in _checklistQuestionRepository.GetAll() on clqp.ChecklistQuestionId equals ql.Id into ps4
                      from ql in ps4.DefaultIfEmpty()
                      join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id into ps2
                      from sl in ps2.DefaultIfEmpty()
                      join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id into ps1
                      from cm in ps1.DefaultIfEmpty()

                      where cm.ChecklistDetailId == checklistId.Value
                      group new { op.OrganizationProcessName, op.Id } by new { op.OrganizationProcessName, op.Id } into grp
                      orderby grp.Key.Id

                      select new OrganizationProcessDto
                      {

                          Id = grp.Key.Id,
                          OrganizationProcessName = grp.Key.OrganizationProcessName,

                      }
                                    ).ToList();





            return PartialView("_GetProcecces", OP);
        }

        #region Checklist By Clause
        public async Task<ActionResult> InternalAuditPlanChecklist(int? auditPlanId, int? checklistId, int? auditscheduleId, bool isthere = false)
        {


            int icId = 0;
            if (!isthere)
            {
                var AuditCheck = (from ac in _internalAuditPlanChecklistRepository.GetAll()
                                  where ac.InternalAuditPlanId == auditPlanId
                                  select ac).FirstOrDefault();
                if (AuditCheck == null)
                {
                    var IC = new InternalAuditPlanChecklist();
                    IC.ChecklistId = checklistId.Value;
                    IC.InternalAuditPlanId = auditPlanId.Value;
                    IC.Type = 1;
                    if (AbpSession.TenantId != null)
                    {
                        IC.TenantId = (int?)AbpSession.TenantId;
                    }
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {

                        icId = await _internalAuditPlanChecklistRepository.InsertAndGetIdAsync(IC);

                        CreateOrEditInternalAuditScheduleDto auditS = new CreateOrEditInternalAuditScheduleDto
                        {
                            Id = auditscheduleId,
                            Status = (int?)GRC.Status.ModuleStatusNames.Audit.InProgress
                        };
                        var id = await _internalAuditSchedulesAppService.CreateOrEdit(auditS);
                        await _unitOfWorkManager.Current.SaveChangesAsync();

                        unitOfWork.Complete();
                    }



                }
                else
                {
                    icId = AuditCheck.Id;
                }
            }
            else
            {
                icId = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                        where acId.InternalAuditPlanId == auditPlanId
                        select acId.Id).FirstOrDefault();
            }
            List<ChecklistQuestionDto> ChecklistQuestions = new List<ChecklistQuestionDto>();
            List<ChecklistSubClauseDto> ChecklistSubClauses = new List<ChecklistSubClauseDto>();

            //var data = (from cld in _checklistDetailRepository.GetAll()
            //               .Include(c => c.ChecklistMasters)
            //               .ThenInclude(d => d.ChecklistSubClauses)
            //               .ThenInclude(e => e.ChecklistQuestions)
            //            where cld.Id == checklistId.Value 
            //            select cld).ToList();
            //ViewBag.Data = data;

            var data = (from cld in _checklistDetailRepository.GetAll()
                        join cm in _checklistMastersRepository.GetAll() on cld.Id equals cm.ChecklistDetailId //into ps1
                                                                                                              //   from cm in ps1.DefaultIfEmpty()
                        join sl in _checklistSubClauseRepository.GetAll() on cm.Id equals sl.ChecklistMasterId // into ps2
                                                                                                               //   from sl in ps2.DefaultIfEmpty()
                        join ql in _checklistQuestionRepository.GetAll() on sl.Id equals ql.ChecklistSubClauseId //into ps4
                                                                                                                 //    from ql in ps4.DefaultIfEmpty()
                        where cld.Id == checklistId.Value && ql.IsClauseQuestion == true
                        group new { cm, sl } by new { checklistid = cm.ChecklistDetailId, checkquesId = ql.Id, checklistsubId = sl.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause } into grp
                        orderby grp.Key.checkquesId
                        select new
                        {
                            Count = grp.Count(),
                            Name = grp.Key.checklistclause,
                            Id = grp.Key.checllistid,
                            checkquesId = grp.Key.checkquesId,
                            Question = grp.Key.question,
                            SubName = grp.Key.checklistsub,
                            SubId = grp.Key.checklistsubId
                        }
                                ).ToList();

            var data20 = data.GroupBy(c => new { c.Id, c.Name }).ToList();

            List<Masters> Ar = new List<Masters>();

            foreach (var itm in data20)
            {

                Masters Ars = new Masters();
                List<Clauses> S = new List<Clauses>();

                Ars.MasterName = itm.Key.Name;
                Ars.MasterId = itm.Key.Id;
                var data21 = itm.GroupBy(c => new { c.SubName, c.SubId });

                foreach (var itm1 in data21)
                {
                    Clauses S1 = new Clauses();
                    List<Ques> Q3 = new List<Ques>();


                    S1.ClauseName = itm1.Key.SubName;
                    S1.ClauseId = itm1.Key.SubId;
                    S.Add(S1);
                    foreach (var itm2 in itm1)
                    {
                        Ques Q2 = new Ques();
                        Q2.QId = itm2.checkquesId;
                        Q2.Question = itm2.Question;
                        Q3.Add(Q2);
                    }

                    S1.Questions = new List<Ques>();

                    S1.Questions.AddRange(Q3);

                }
                Ars.Clauses = new List<Clauses>();
                Ars.Clauses.AddRange(S);
                Ar.Add(Ars);
            }

            ViewData["Data"] = Ar;
            //var data = (from cld in _checklistDetailRepository.GetAll()
            //               .Include(c=>c.ChecklistMasters)
            //               .ThenInclude(d=>d.ChecklistSubClauses)
            //               .ThenInclude(e=>e.ChecklistQuestions)
            //               join acId in _internalAuditPlanChecklistRepository.GetAll() on cld.Id equals acId.ChecklistId
            //               where cld.Id == checklistId.Value && acId.Id == icId
            //            select cld).ToList();
            //ViewBag.Data = data;


            var viewModel = new CreateOrEditChecklistDetailViewModel()
            {
                InternalAuditChecklistId = icId,
                InternalAuditPlanId = auditPlanId.Value,
                AuditScheduleId = auditscheduleId,
                ChecklistType = 1
            };




            return View(viewModel);
        }
        [HttpPost]
        public async Task<ActionResult> AddEditQuestion(int id, int ChecklistSubClauseId, int PlanId,
    int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {
            // Initialize variables
            //ChecklistQuestion getChecklistQuestionForEditOutput;
            //CreateOrEditAuditQuestionDto auditQ;
            GetChecklistQuestionForEditOutput getChecklistQuestionForEditOutput;
            getChecklistQuestionForEditOutput = await _internalAuditPlansAppService.AddEditQuestion(id, ChecklistSubClauseId, PlanId,
                 InternalAuditPlanChecklistId, flow, CLC);

                      // Create and return the view model
            var model = new CreateOrEditAuditQuestionViewModel()
            {
                AuditQuestion = getChecklistQuestionForEditOutput.AuditQuestion,
                Question = getChecklistQuestionForEditOutput.ChecklistQuestion.Question,
                QuestionId = (int)getChecklistQuestionForEditOutput.ChecklistQuestion.Id,
                ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistQuestion.ChecklistSubClauseId,
                InternalAuditPlanChecklistId = InternalAuditPlanChecklistId
            };

            return PartialView(model);
        }
        //public async Task<PartialViewResult> AddEditQuestion(int id, int ChecklistSubClauseId,int PlanId, int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        //{
        //    ChecklistQuestion getChecklistQuestionForEditOutput = null;
        //    //int CLQ = 0;
        //    //int AQ = 0;

        //    CreateOrEditAuditQuestionDto AuditQ = new CreateOrEditAuditQuestionDto();
        //    if (flow == "Next")
        //    {
        //        getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id == id) ?? new ChecklistQuestion();

        //        //getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id > id) ?? new ChecklistQuestion();
        //        //if (getChecklistQuestionForEditOutput.Id == 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId > ChecklistSubClauseId) ?? new ChecklistQuestion();
        //        //    ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId;
        //        //    CLC = 0;
        //        //}
        //        AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                 join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                 where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                 && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                                                                 && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                && pck.InternalAuditPlanId == PlanId
        //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //    }
        //    else if (flow == "Previous")
        //    {
        //        getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id == id) ?? new ChecklistQuestion();

        //        //getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id < id).ToList().LastOrDefault() ?? new ChecklistQuestion();
        //        //if (getChecklistQuestionForEditOutput.Id == 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId < ChecklistSubClauseId).ToList().LastOrDefault() ?? new ChecklistQuestion();

        //        //}
        //        if (CLC == 0)
        //        {
        //            CLC = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id < id).ToList().Count + 1;
        //        }
        //        AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                 join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                 where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                 && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                                                                 && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                && pck.InternalAuditPlanId == PlanId
        //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //    }
        //    else
        //    {
        //        //if(ChecklistMasterClauseId != 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = (from clm in _checklistMastersRepository.GetAll()
        //        //                                         join cls in _checklistSubClauseRepository.GetAll() on clm.Id equals cls.ChecklistMasterId
        //        //                                         join clq in _checklistQuestionRepository.GetAll() on cls.Id equals clq.ChecklistSubClauseId
        //        //                                         where clm.Id == ChecklistMasterClauseId
        //        //                                         select clq).FirstOrDefault();
        //        //    if (getChecklistQuestionForEditOutput.Id != 0)
        //        //    {
        //        //        AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //        //                                                                 where aq.QuestionId == getChecklistQuestionForEditOutput.Id 
        //        //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //        //    }
        //        //    else
        //        //    {
        //        //        AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //        //                                                                 where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //        //                                                                 select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //        //    }

        //        //}
        //        // else
        //        if (id == 0)
        //        {
        //            getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.IsClauseQuestion == true).FirstOrDefault();
        //            if (getChecklistQuestionForEditOutput.Id != 0)
        //            {
        //                AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                         join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                         where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                         && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                                                                         && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                        && pck.InternalAuditPlanId == PlanId
        //                                                                         select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //            }
        //            else
        //            {
        //                AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                         join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                         where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                         && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                                                                         && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                        && pck.InternalAuditPlanId == PlanId
        //                                                                         select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();
        //            }
        //        }
        //        else
        //        {
        //            getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.Id == id && c.ChecklistSubClauseId == ChecklistSubClauseId).FirstOrDefault();
        //            AuditQ = ObjectMapper.Map<CreateOrEditAuditQuestionDto>((from aq in _auditQuestionRepository.GetAll()
        //                                                                     join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                                                                     where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                                                                     && aq.ChecklistSubClauseId == ChecklistSubClauseId 
        //                                                                     && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                                                                    && pck.InternalAuditPlanId == PlanId
        //                                                                      select aq).FirstOrDefault()) ?? new CreateOrEditAuditQuestionDto();

        //        }
        //    }


        //    //if (flow == "Next")
        //    //{
        //    //    CLC = CLC + 1;
        //    //}
        //    //else if (flow == "Previous")
        //    //{
        //    //    CLC = CLC - 1;
        //    //}


        //    if (AuditQ.Id != null)
        //    {
        //        var model = new CreateOrEditAuditQuestionViewModel()
        //        {
        //            AuditQuestion = AuditQ,
        //            Question = getChecklistQuestionForEditOutput.Question,
        //            QuestionId = getChecklistQuestionForEditOutput.Id,
        //            ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId,
        //            InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
        //            //CLQ=CLQ,
        //            //AQ=AQ,
        //            //   CLC = CLC
        //        };
        //        return PartialView(model);
        //    }
        //    else
        //    {
        //        var model = new CreateOrEditAuditQuestionViewModel()
        //        {
        //            AuditQuestion = AuditQ,
        //            Question = getChecklistQuestionForEditOutput.Question,
        //            QuestionId = getChecklistQuestionForEditOutput.Id,
        //            ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId,
        //            InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
        //            //CLQ = CLQ,
        //            //AQ = AQ

        //        };
        //        return PartialView(model);
        //    }

        //}
        [HttpPost]
        public async Task<ViewComponentResult> AddEditQuestionClauseVC(int id, int ChecklistSubClauseId, int PlanId,
    int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {

            return ViewComponent("AddEditQuestionClause", new { id, ChecklistSubClauseId, PlanId, ChecklistMasterClauseId, InternalAuditPlanChecklistId, flow, CLC });


        }
        [HttpPost]
        public async Task<ViewComponentResult> ChecklistProgress(int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool isProcess, bool isOverall, int? OrganizationProessId)
        {

            return ViewComponent("ChecklistProgress", new { ChecklistSubClauseId = ChecklistSubClauseId, InternalAuditPlanChecklistId = InternalAuditPlanChecklistId, isProcess = isProcess, isOverall = isOverall, OrganizationProcessId = OrganizationProessId });


        }
        [HttpPost]
        public async Task<ViewComponentResult> AuditQuestionProfile(int? Id, int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool IsProcess, int? OrganizationProcessId)
        {

            return ViewComponent("AuditQuestionProfile", new { Id = Id, ChecklistSubClauseId = ChecklistSubClauseId, InternalAuditPlanChecklistId = InternalAuditPlanChecklistId, IsProcess = IsProcess, OrganizationProcessId = OrganizationProcessId });


        }

        [HttpPost]
        public async Task<ViewComponentResult> GetPrevAndNextClauseVC(int id, int ChecklistSubClauseId)
        {

            return ViewComponent("GetPrevAndNextClause", new { id = id, ChecklistSubClauseId });


        }
        #endregion


        #region Checklist By Process
        public async Task<ActionResult> InternalAuditPlanChecklistByProcess(int? auditPlanId, int? checklistId, int? auditscheduleId, string Processes, bool isthere = false)
        {

            List<ChecklistQuestionDto> ChecklistQuestion = new List<ChecklistQuestionDto>();
            List<ChecklistQuestionDto> ChecklistQuestions = new List<ChecklistQuestionDto>();
            CreateOrEditChecklistDetailDto ChecklistDetail = null;
            List<ChecklistSubClauseDto> ChecklistSubClauses = new List<ChecklistSubClauseDto>();
            List<int> integers=null;
            int icId = 0;
            if (!isthere)
            {

                var AuditCheck = (from ac in _internalAuditPlanChecklistRepository.GetAll()
                                  where ac.InternalAuditPlanId == auditPlanId
                                  select ac).FirstOrDefault();

                if (AuditCheck == null)
                {
                    integers = Processes.Split(',').Select(int.Parse).ToList();

                    var IC = new InternalAuditPlanChecklist();
                    IC.ChecklistId = checklistId.Value;
                    IC.InternalAuditPlanId = auditPlanId.Value;
                    IC.Type = 2;
                    IC.Processes = Processes;
                    if (AbpSession.TenantId != null)
                    {
                        IC.TenantId = (int?)AbpSession.TenantId;
                    }
                    using (var unitOfWork = _unitOfWorkManager.Begin())
                    {

                        icId = await _internalAuditPlanChecklistRepository.InsertAndGetIdAsync(IC);

                        CreateOrEditInternalAuditScheduleDto auditS = new CreateOrEditInternalAuditScheduleDto
                        {
                            Id = auditscheduleId,
                            Status = (int?)GRC.Status.ModuleStatusNames.Audit.InProgress
                        };
                        var id = await _internalAuditSchedulesAppService.CreateOrEdit(auditS);
                        await _unitOfWorkManager.Current.SaveChangesAsync();

                        unitOfWork.Complete();
                    }



                }
                else
                {
                    icId = AuditCheck.Id;
                    if(AuditCheck.Processes!=null)
                    integers = AuditCheck.Processes.Split(',').Select(int.Parse).ToList();

                }
            }
            else
            {
                var Iucl = (from acId in _internalAuditPlanChecklistRepository.GetAll()
                            where acId.InternalAuditPlanId == auditPlanId
                            select acId).FirstOrDefault();
                icId = Iucl.Id;
                if (Iucl.Processes != null)
                    integers = Iucl.Processes.Split(',').Select(int.Parse).ToList();

            }



            //var data = _checklistDetailRepository.GetAll()
            //              .Include(c => c.ChecklistMasters)
            //              .ThenInclude(d => d.ChecklistSubClauses)
            //              .ThenInclude(e => e.ChecklistQuestions).Where(c => c.Id == checklistId.Value).ToList();
            // .ThenInclude(e => e.ChecklistQuestionOrganizationProcesses)
            //  .ThenInclude(e => e.OrganizationProcessFk)
            //   ViewBag.Data = data;
            //var getInternalAuditPlanForViewDto = await _internalAuditPlansAppService.GetInternalAuditPlanForView(id);

            //ChecklistDetail = ObjectMapper.Map<CreateOrEditChecklistDetailDto>(_checklistDetailRepository.Get(checklistId.Value));
            //ChecklistMaster = ObjectMapper.Map<List<ChecklistMasterDto>>((from o in _checklistMastersRepository.GetAllList()
            //                                                              where o.ChecklistDetailId == checklistId
            //                                                              select o).ToList());
            //ChecklistDetail.ChecklistMasterList = new List<ChecklistMasterDto>();
            //ChecklistDetail.ChecklistMasterList.AddRange(ChecklistMaster);
            //for (int i = 0; i < ChecklistMaster.Count; i++)
            //{

            //    ChecklistSubClause = ObjectMapper.Map<List<ChecklistSubClauseDto>>((from o in _checklistSubClauseRepository.GetAllList()
            //                                                                        where o.ChecklistMasterId == ChecklistMaster[i].Id
            //                                                                        select o).ToList());

            //    ChecklistMaster[i].ChecklistSubClause = new List<ChecklistSubClauseDto>();
            //    ChecklistSubClauses.AddRange(ChecklistSubClause);
            //    ChecklistMaster[i].ChecklistSubClause.AddRange(ChecklistSubClause);
            //    for (int j = 0; j < ChecklistMaster[i].ChecklistSubClause.Count; j++)
            //    {

            //        ChecklistQuestion = ObjectMapper.Map<List<ChecklistQuestionDto>>((from o in _checklistQuestionRepository.GetAllList()
            //                              where o.ChecklistSubClauseId == ChecklistMaster[i].ChecklistSubClause[j].Id
            //                              select o).ToList());
            //        ChecklistQuestions.AddRange(ChecklistQuestion);
            //        ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion = new List<ChecklistQuestionDto>();
            //        ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion.AddRange(ChecklistQuestion);
            //    }
            //}
            if (integers != null)
            {
                var OP = (from op in _organizationProcessRepository.GetAll()
                          join clqp in _checklistQuestionOrganizationProcessRepository.GetAll() on op.Id equals clqp.OrganizationProcessId into ps3
                          from clqp in ps3.DefaultIfEmpty()
                          join ql in _checklistQuestionRepository.GetAll() on clqp.ChecklistQuestionId equals ql.Id into ps4
                          from ql in ps4.DefaultIfEmpty()
                          join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id into ps2
                          from sl in ps2.DefaultIfEmpty()
                          join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id into ps1
                          from cm in ps1.DefaultIfEmpty()
                          join cl in _internalAuditPlanChecklistRepository.GetAll() on cm.ChecklistDetailId equals cl.ChecklistId into ps5
                          from cl in ps5.DefaultIfEmpty()
                          where cl.InternalAuditPlanId == auditPlanId && integers.Contains(op.Id)
                          group new { cm, sl, clqp, op } by new { planchecklistId = cl.Id, checklistid = cm.ChecklistDetailId, checkquesId = ql.Id, organizationP = op.OrganizationProcessName, organiId = op.Id, checklistsubId = sl.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause } into grp
                          orderby grp.Key.organiId

                          select new
                          {
                              Count = grp.Count(),
                              Name = grp.Key.checklistclause,
                              Id = grp.Key.checllistid,
                              planchecklistId = grp.Key.planchecklistId,
                              checkquesId = grp.Key.checkquesId,
                              Opid = grp.Key.organiId,
                              OrganizationProcess = grp.Key.organizationP,
                              Question = grp.Key.question,
                              SubName = grp.Key.checklistsub,
                              SubId = grp.Key.checklistsubId
                          }
                                    ).ToList();

                var data20 = OP.GroupBy(c => new { c.OrganizationProcess, c.Opid, c.planchecklistId }).ToList();
                //  var data21 = OP.GroupBy(c => new { c.SubId, c.SubName }).ToList();

                List<OrganizationP> Ar = new List<OrganizationP>();


                foreach (var itm in data20)
                {

                    OrganizationP Ars = new OrganizationP();
                    List<Clauses> S = new List<Clauses>();

                    Ars.ProcssName = itm.Key.OrganizationProcess;
                    Ars.ProcessId = itm.Key.Opid;
                    Ars.PlanchecklistId = itm.Key.planchecklistId;
                    var data21 = itm.GroupBy(c => new { c.SubName, c.SubId });

                    foreach (var itm1 in data21)
                    {
                        Clauses S1 = new Clauses();
                        List<Ques> Q3 = new List<Ques>();


                        S1.ClauseName = itm1.Key.SubName;
                        S1.ClauseId = itm1.Key.SubId;
                        S.Add(S1);
                        foreach (var itm2 in itm1)
                        {
                            Ques Q2 = new Ques();
                            Q2.QId = itm2.checkquesId;
                            Q2.Question = itm2.Question;
                            Q3.Add(Q2);
                        }

                        S1.Questions = new List<Ques>();

                        S1.Questions.AddRange(Q3);

                    }
                    Ars.SubClause = new List<Clauses>();
                    Ars.SubClause.AddRange(S);
                    Ar.Add(Ars);
                }

                ViewData["Data"] = Ar;
                //  TempData["Data"] = Ar.ToList();
                var viewModel = new CreateOrEditChecklistDetailViewModel()
                {
                    ChecklistDetail = ChecklistDetail,
                    InternalAuditPlanId = auditPlanId,
                    AuditScheduleId = auditscheduleId,

                    ChecklistType = 2,

                    //  ChecklistSubClause=subClause,
                    //   ChecklistQuestionSingle =cq,
                    InternalAuditChecklistId = icId
                };





                return View(viewModel);
            }
            else
            {
                var OP = (from op in _organizationProcessRepository.GetAll()
                          join clqp in _checklistQuestionOrganizationProcessRepository.GetAll() on op.Id equals clqp.OrganizationProcessId into ps3
                          from clqp in ps3.DefaultIfEmpty()
                          join ql in _checklistQuestionRepository.GetAll() on clqp.ChecklistQuestionId equals ql.Id into ps4
                          from ql in ps4.DefaultIfEmpty()
                          join sl in _checklistSubClauseRepository.GetAll() on ql.ChecklistSubClauseId equals sl.Id into ps2
                          from sl in ps2.DefaultIfEmpty()
                          join cm in _checklistMastersRepository.GetAll() on sl.ChecklistMasterId equals cm.Id into ps1
                          from cm in ps1.DefaultIfEmpty()
                          join cl in _internalAuditPlanChecklistRepository.GetAll() on cm.ChecklistDetailId equals cl.ChecklistId into ps5
                          from cl in ps5.DefaultIfEmpty()
                          where cl.InternalAuditPlanId == auditPlanId 
                          group new { cm, sl, clqp, op } by new { planchecklistId = cl.Id, checklistid = cm.ChecklistDetailId, checkquesId = ql.Id, organizationP = op.OrganizationProcessName, organiId = op.Id, checklistsubId = sl.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause } into grp
                          orderby grp.Key.organiId

                          select new
                          {
                              Count = grp.Count(),
                              Name = grp.Key.checklistclause,
                              Id = grp.Key.checllistid,
                              planchecklistId = grp.Key.planchecklistId,
                              checkquesId = grp.Key.checkquesId,
                              Opid = grp.Key.organiId,
                              OrganizationProcess = grp.Key.organizationP,
                              Question = grp.Key.question,
                              SubName = grp.Key.checklistsub,
                              SubId = grp.Key.checklistsubId
                          }
                              ).ToList();

                var data20 = OP.GroupBy(c => new { c.OrganizationProcess, c.Opid, c.planchecklistId }).ToList();
                //  var data21 = OP.GroupBy(c => new { c.SubId, c.SubName }).ToList();

                List<OrganizationP> Ar = new List<OrganizationP>();


                foreach (var itm in data20)
                {

                    OrganizationP Ars = new OrganizationP();
                    List<Clauses> S = new List<Clauses>();

                    Ars.ProcssName = itm.Key.OrganizationProcess;
                    Ars.ProcessId = itm.Key.Opid;
                    Ars.PlanchecklistId = itm.Key.planchecklistId;
                    var data21 = itm.GroupBy(c => new { c.SubName, c.SubId });

                    foreach (var itm1 in data21)
                    {
                        Clauses S1 = new Clauses();
                        List<Ques> Q3 = new List<Ques>();


                        S1.ClauseName = itm1.Key.SubName;
                        S1.ClauseId = itm1.Key.SubId;
                        S.Add(S1);
                        foreach (var itm2 in itm1)
                        {
                            Ques Q2 = new Ques();
                            Q2.QId = itm2.checkquesId;
                            Q2.Question = itm2.Question;
                            Q3.Add(Q2);
                        }

                        S1.Questions = new List<Ques>();

                        S1.Questions.AddRange(Q3);

                    }
                    Ars.SubClause = new List<Clauses>();
                    Ars.SubClause.AddRange(S);
                    Ar.Add(Ars);
                }

                ViewData["Data"] = Ar;
                //  TempData["Data"] = Ar.ToList();
                var viewModel = new CreateOrEditChecklistDetailViewModel()
                {
                    ChecklistDetail = ChecklistDetail,
                    InternalAuditPlanId = auditPlanId,
                    AuditScheduleId = auditscheduleId,

                    ChecklistType = 2,

                    //  ChecklistSubClause=subClause,
                    //   ChecklistQuestionSingle =cq,
                    InternalAuditChecklistId = icId
                };





                return View(viewModel);
            }
               
          
        }

        [HttpPost]
        public async Task<ActionResult> AddEditQuestionByProcess(int id, int OrganizationProcessId, int PlanId,
    int ChecklistSubClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {
            // Initialize common variables
            GetChecklistQuestionForEditOutput getChecklistQuestionForEditOutput;
            getChecklistQuestionForEditOutput = await _internalAuditPlansAppService.AddEditQuestionByProcess(id, OrganizationProcessId, PlanId,
                ChecklistSubClauseId, InternalAuditPlanChecklistId, flow, CLC);

            // Prepare view model
            var model = new CreateOrEditAuditQuestionViewModel()
            {
                AuditQuestion = getChecklistQuestionForEditOutput.AuditQuestion,
                Question = getChecklistQuestionForEditOutput.ChecklistQuestion?.Question ?? string.Empty,
                QuestionId = getChecklistQuestionForEditOutput.ChecklistQuestion?.Id ?? 0,
                ChecklistSubClauseId = ChecklistSubClauseId,
                InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
                OrganizationProessId = OrganizationProcessId,
                CLQ = 0, // These values weren't being set in the original code
                AQ = 0   // except in some cases that were commented out
            };

            return PartialView(model);
        }
        //public PartialViewResult AddEditQuestionByProcess(int id, int OrganizationProcessId, int PlanId, int ChecklistSubClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        //{
        //    ChecklistQuestion getChecklistQuestionForEditOutput = null;
        //    int CLQ = 0;
        //    int AQ = 0;
        //    //  var getChecklistQuestion = JsonConvert.DeserializeObject<List<OrganizationP>>(TempData["Data"].ToString()) ;
        //    //   getChecklistQuestion = getChecklistQuestion.Distinct().ToList(); 
        //    //TempData["Question"] = JsonConvert.SerializeObject(cqs);
        //    //TempData["SubClause"] = JsonConvert.SerializeObject(subClause);

        //    CreateOrEditAuditQuestionDto AuditQ = new CreateOrEditAuditQuestionDto();

        //    if (flow == "Next")
        //    {
        //        getChecklistQuestionForEditOutput = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                                             join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                                             join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                                             where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                                             select clq).FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id == id) ?? new ChecklistQuestion();

        //        // commented by asim on 12-30-2021 because change in next and prev logic
        //        //(from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //        //                                 join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //        //                                 join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //        //                                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //        //                                 select clq).FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id > id) ?? new ChecklistQuestion();
        //        //if (getChecklistQuestionForEditOutput.Id == 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId > ChecklistSubClauseId) ?? new ChecklistQuestion();
        //        //    ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId;
        //        //    CLC = 0;
        //        //}
        //        AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                  join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id 
        //                  where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                  && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                && aq.OrganizationProessId == OrganizationProcessId
        //                && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                && pck.InternalAuditPlanId==PlanId
        //                  select new CreateOrEditAuditQuestionDto
        //                  {
        //                      Id = aq.Id,
        //                      Description = aq.Description,
        //                      FindingId = aq.FindingId,
        //                      ReportFinding = aq.ReportFinding,
        //                      FilePath = aq.FilePath,
        //                      QuestionId = aq.QuestionId,
        //                      InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                      ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                      OrganizationProessId = aq.OrganizationProessId,
        //                      CreatorUserId = aq.CreatorUserId,
        //                      LastModifierUserId = aq.LastModifierUserId

        //                  }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
        //    }
        //    else if (flow == "Previous")
        //    {
        //        getChecklistQuestionForEditOutput = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                                             join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                                             join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                                             where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                                             select clq).FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id == id) ?? new ChecklistQuestion();


        //        // commented by asim on 12-30-2021 because change in next and prev logic
        //        //(from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //        //                                 join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //        //                                 join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //        //                                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //        //                                 && clq.Id < id
        //        //                                 select clq).ToList().LastOrDefault() ?? new ChecklistQuestion();
        //        //(from up in getChecklistQuestion
        //        //                                     join clr in _checklistQuestionOrganizationProcessRepository.GetAll() on up.Id equals clr.ChecklistQuestionId
        //        //                                     where up.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //        //                                     && up.Id < id
        //        //                                     select up).ToList().LastOrDefault() ?? new ChecklistQuestionDto();
        //        //if (getChecklistQuestionForEditOutput.Id == 0)
        //        //{
        //        //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId < ChecklistSubClauseId).ToList().LastOrDefault() ?? new ChecklistQuestion();

        //        //}
        //        if (CLC == 0)
        //        {
        //            CLC = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                   join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                   join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                   where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                   && clq.Id < id
        //                   select clq).ToList().Count + 1;
        //        }
        //        AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                  join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id 
        //                  where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                  && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                && aq.OrganizationProessId == OrganizationProcessId
        //                && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                && pck.InternalAuditPlanId==PlanId
        //                  select new CreateOrEditAuditQuestionDto
        //                  {
        //                      Id = aq.Id,
        //                      Description = aq.Description,
        //                      FindingId = aq.FindingId,
        //                      ReportFinding = aq.ReportFinding,
        //                      FilePath = aq.FilePath,
        //                      QuestionId = aq.QuestionId,
        //                      InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                      ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                      OrganizationProessId = aq.OrganizationProessId,
        //                      CreatorUserId = aq.CreatorUserId,
        //                      LastModifierUserId = aq.LastModifierUserId


        //                  }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
        //    }
        //    else
        //    {
        //        if (id == 0)
        //        {
        //            getChecklistQuestionForEditOutput = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                                                 join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                                                 join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                                                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                                                 select clq).FirstOrDefault() ?? new ChecklistQuestion();
        //            if (getChecklistQuestionForEditOutput.Id != 0)
        //            {
        //                AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                           join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                           where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                           && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                         && aq.OrganizationProessId == OrganizationProcessId
        //                         && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                         && pck.InternalAuditPlanId == PlanId
        //                           select new CreateOrEditAuditQuestionDto
        //                          {
        //                              Id = aq.Id,
        //                              Description = aq.Description,
        //                              FindingId = aq.FindingId,
        //                              ReportFinding = aq.ReportFinding,
        //                              FilePath = aq.FilePath,
        //                              QuestionId = aq.QuestionId,
        //                              InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                              ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                              OrganizationProessId = aq.OrganizationProessId,
        //                              CreatorUserId = aq.CreatorUserId,
        //                              LastModifierUserId = aq.LastModifierUserId
        //                          }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
        //            }
        //            else
        //            {
        //                AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                           join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                           where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                           && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                         && aq.OrganizationProessId == OrganizationProcessId
        //                         && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                         && pck.InternalAuditPlanId == PlanId
        //                           select new CreateOrEditAuditQuestionDto
        //                          {
        //                              Id = aq.Id,
        //                              Description = aq.Description,
        //                              FindingId = aq.FindingId,
        //                              ReportFinding = aq.ReportFinding,
        //                              FilePath = aq.FilePath,
        //                              QuestionId = aq.QuestionId,
        //                              InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                              ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                              OrganizationProessId = aq.OrganizationProessId,
        //                              CreatorUserId = aq.CreatorUserId,
        //                              LastModifierUserId = aq.LastModifierUserId
        //                          }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
        //            }
        //        }
        //        else
        //        {
        //            getChecklistQuestionForEditOutput = (from clr in _checklistQuestionOrganizationProcessRepository.GetAll()
        //                                                 join clq in _checklistQuestionRepository.GetAll() on clr.ChecklistQuestionId equals clq.Id
        //                                                 join cls in _checklistSubClauseRepository.GetAll() on clq.ChecklistSubClauseId equals cls.Id
        //                                                 where clq.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId == OrganizationProcessId
        //                                                 select clq).FirstOrDefault();
        //            AuditQ = (from aq in _auditQuestionRepository.GetAll()
        //                       join pck in _internalAuditPlanChecklistRepository.GetAll() on aq.InternalAuditPlanChecklistId equals pck.Id
        //                       where aq.QuestionId == getChecklistQuestionForEditOutput.Id
        //                       && aq.ChecklistSubClauseId == ChecklistSubClauseId
        //                     && aq.OrganizationProessId == OrganizationProcessId
        //                     && aq.InternalAuditPlanChecklistId == InternalAuditPlanChecklistId
        //                     && pck.InternalAuditPlanId == PlanId
        //                       select new CreateOrEditAuditQuestionDto
        //                      {
        //                          Id = aq.Id,
        //                          Description = aq.Description,
        //                          FindingId = aq.FindingId,
        //                          ReportFinding = aq.ReportFinding,
        //                          FilePath = aq.FilePath,
        //                          QuestionId = aq.QuestionId,
        //                          InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
        //                          ChecklistSubClauseId = aq.ChecklistSubClauseId,
        //                          OrganizationProessId = aq.OrganizationProessId,
        //                          CreatorUserId = aq.CreatorUserId,
        //                          LastModifierUserId = aq.LastModifierUserId
        //                      }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();

        //        }
        //    }
        //    // var question = getChecklistQuestion.Distinct();
        //    // CLQ =(from up in question
        //    //       join clr in _checklistQuestionOrganizationProcessRepository.GetAll() on up.Id equals clr.ChecklistQuestionId
        //    //       where up.ChecklistSubClauseId == ChecklistSubClauseId && clr.OrganizationProcessId==OrganizationProcessId
        //    //       select up).Count();
        //    //AQ = _auditQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.OrganizationProessId== OrganizationProcessId).Count();

        //    //if (flow == "Next")
        //    //{
        //    //    CLC = CLC + 1;
        //    //}
        //    //else if (flow == "Previous")
        //    //{
        //    //    CLC = CLC - 1;
        //    //}


        //    if (AuditQ.Id != null)
        //    {
        //        var model = new CreateOrEditAuditQuestionViewModel()
        //        {
        //            AuditQuestion = AuditQ,
        //            Question = getChecklistQuestionForEditOutput.Question,
        //            QuestionId = getChecklistQuestionForEditOutput.Id,
        //            ChecklistSubClauseId = ChecklistSubClauseId,
        //            InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
        //            //  CLQ = CLQ,
        //            // AQ = AQ,
        //            //  CLC = CLC,
        //            OrganizationProessId = OrganizationProcessId
        //        };
        //        return PartialView(model);
        //    }
        //    else
        //    {
        //        var model = new CreateOrEditAuditQuestionViewModel()
        //        {
        //            AuditQuestion = AuditQ,
        //            Question = getChecklistQuestionForEditOutput.Question,
        //            QuestionId = getChecklistQuestionForEditOutput.Id,
        //            ChecklistSubClauseId = ChecklistSubClauseId,
        //            InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
        //            OrganizationProessId = OrganizationProcessId,

        //            CLQ = CLQ,
        //            AQ = AQ

        //        };
        //        return PartialView(model);
        //    }

        //}


        [HttpPost]
        public async Task<ViewComponentResult> AddEditQuestionProcessVC(int id, int OrganizationProcessId, int PlanId,
    int ChecklistSubClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {

            return ViewComponent("AddEditQuestionProcess", new { id, OrganizationProcessId, PlanId, ChecklistSubClauseId, InternalAuditPlanChecklistId, flow , CLC });


        }


        [HttpPost]
        public async Task<ViewComponentResult> GetPrevAndNextProcessVC(int id, int ChecklistSubClauseId, int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {

            return ViewComponent("GetPrevAndNextClause", new { id = id, ChecklistSubClauseId, ChecklistMasterClauseId, InternalAuditPlanChecklistId });


        }

        #endregion
        public class DistinctAuthor : IEquatable<DistinctAuthor>
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }

            public bool Equals(DistinctAuthor other)
            {
                if (FirstName == other.FirstName && LastName == other.LastName)
                    return true;

                return false;
            }

            public override int GetHashCode()
            {
                int hashFirstName = FirstName == null ? 0 : FirstName.GetHashCode();
                int hashLastName = LastName == null ? 0 : LastName.GetHashCode();

                return hashFirstName ^ hashLastName;
            }
        }


        //public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        //{
        //    HashSet<TKey> seenKeys = new HashSet<TKey>();
        //    foreach (TSource element in source)
        //    {
        //        if (seenKeys.Add(keySelector(element)))
        //        {
        //            yield return element;
        //        }
        //    }
        //}

        public class Masters
        {
            public string MasterName { get; set; }
            public int MasterId { get; set; }
            public List<Clauses> Clauses { get; set; }

        }
        public class Clauses
        {
            public string ClauseName { get; set; }
            public int ClauseId { get; set; }
            public List<Ques> Questions { get; set; }

        }
        public class Ques
        {

            public string Question { get; set; }
            public int QId { get; set; }

        }
        public class OrganizationP
        {
            public List<Clauses> SubClause { get; set; }
            public string ProcssName { get; set; }
            public int ProcessId { get; set; }
            public int PlanchecklistId { get; set; }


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

        public async Task<List<UserListDto>> GetAuditors(int id)
        {

            var User = ObjectMapper.Map<List<UserListDto>>((from o1 in _internalAuditPlanAuditorRepository.GetAll()
                                                            join o2 in _userRepository.GetAll() on o1.AuditorId equals o2.Id
                                                            where o1.InternalAuditPlanId == id
                                                            select o2).ToList());
            return User;
        }
        public async Task<List<UserListDto>> GetAuditTeams(int id)
        {

            var User = ObjectMapper.Map<List<UserListDto>>((from o1 in _internalAuditPlanAuditTeamRepository.GetAll()
                                                            join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                                                            where o1.InternalAuditPlanId == id
                                                            select o2).ToList());
            return User;
        }

        public async Task<List<string>> GetDepartments(int id)
        {

            var DepartmentsName = (from o1 in _internalAuditScheduleDepartmentsRepository.GetAll()
                                   join o2 in _organizationUnitRepository.GetAll() on o1.OrganizationUnitId equals o2.Id
                                   where o1.InternalAuditScheduleId == id
                                   select o2.DisplayName).ToList();
            return DepartmentsName;
        }
        public async Task<List<string>> GetCriteria(int id)
        {

            var AuditCriteriaName = (from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                     join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                     where o1.InternalAuditScheduleId == id
                                     select o2.AuditCriteriaName).ToList();
            return AuditCriteriaName;
        }

    
        public async Task<ActionResult> AuditPlanReport(int id)
        {
            var data = (from a in _internalAuditActivityRepository.GetAll()

                        let Department = (from ad in _internalAuditActivityDepartmentRepository.GetAll()
                                          join ou in _organizationUnitRepository.GetAll() on ad.OrganizationUnitId equals ou.Id
                                          where ad.InternalAuditActivityId == a.Id
                                          select ou.DisplayName).ToList()

                        //let Team = ObjectMapper.Map<List<UserListDto>>((from o1 in _internalAuditActivityAuditTeamRepository.GetAll()
                        //                                                join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                        //                                                where o1.InternalAuditActivityId == a.Id
                        //                                                select o2).ToList())

                        let AuditTeamsNames = (from o1 in _internalAuditActivityAuditTeamRepository.GetAll()
                                                  join o2 in _userRepository.GetAll()
                                                 on o1.AuditTeamId equals o2.Id
                                                  where o1.InternalAuditActivityId == a.Id
                                                  select o2.FullName).ToList()
                        where a.InternalAuditPlanId == id
                        select new InternalAuditActivityDto
                        {
                            StartTime = a.StartTime,
                            EndTime = a.EndTime,
                            Description = a.Description,
                            AuditTeamName = string.Join(", ", AuditTeamsNames),
                            DepartmentName = string.Join(", ", Department),
                            DayDate = a.DayDate
                        })
                                                                    .OrderBy(a => a.DayDate)
                  .ThenBy(a => a.StartTime)
                  .ThenBy(a => a.EndTime).ToList();

            


            var internalAuditSchedules = (from o in _internalAuditScheduleRepository.GetAll()
                                          join ia in _internalAuditPlanRepository.GetAll() on o.Id equals ia.InternalAuditScheduleId into ps1
                                          from ia in ps1.DefaultIfEmpty()
                                          let InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia)
                                          where ia.Id == id
                                          select new GetInternalAuditScheduleForViewDto
                                          {
                                              InternalAuditSchedule = new InternalAuditScheduleDto
                                              {
                                                  AuditType = AuditTypeName(o.AuditTypeId),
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
                                                  AutoCode= o.AutoCode,
                                                  TenantId= o.TenantId,

                                              },
                                              TenantId = o.TenantId,
                                              UserId= AbpSession.UserId,
                                              InternalAuditPlan = InternalAuditPlans,
                                          }).FirstOrDefault();

            internalAuditSchedules.AuditCriteria = string.Join(", ", await GetCriteria(internalAuditSchedules.InternalAuditSchedule.Id));
            internalAuditSchedules.OrganizationUnit = string.Join(", ", await GetDepartments(internalAuditSchedules.InternalAuditSchedule.Id));
            internalAuditSchedules.Auditor = await GetAuditors(id);
            internalAuditSchedules.AuditTeam = await GetAuditTeams(id);
            internalAuditSchedules.ReportLeadAuditor = await GetAuditorsReport(id);
            internalAuditSchedules.ReportAuditorTeams = await GetAuditTeamsReport(id);
            internalAuditSchedules.LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync();
            //  internalAuditSchedules.InternalAuditPlan.InternalAuditActivities = groupedActivities.SelectMany(g => g.Activities).ToList();
            internalAuditSchedules.InternalAuditPlan.InternalAuditActivities = data.ToList();


            var report = new PredefinedReports.AuditPlanReport();
            report.DataSource = new List<GetInternalAuditScheduleForViewDto> { internalAuditSchedules };
            return View(report);
        }

        public async Task<string> GetAuditTeamsReport(int id)
        {
            var userNames = (from o1 in _internalAuditPlanAuditTeamRepository.GetAll()
                             join o2 in _userRepository.GetAll() on o1.AuditTeamId equals o2.Id
                             where o1.InternalAuditPlanId == id
                             select $"{o2.Name} {o2.Surname}").ToList();

            return string.Join(", ", userNames);

        }
        public async Task<string> GetAuditorsReport(int id)
        {

            var userAuditour = (from o1 in _internalAuditPlanAuditorRepository.GetAll()
                                                            join o2 in _userRepository.GetAll() on o1.AuditorId equals o2.Id
                                                            where o1.InternalAuditPlanId == id
                                                 select $"{o2.Name} {o2.Surname}").ToList();
            return string.Join(", ",userAuditour);
        }
        public async Task<ActionResult> SendEmail()
        {
            ViewBag.UserList = await _internalAuditPlansAppService.UserListWithDepartmentEmail();

            return PartialView("_SendEmail");

        }
    }

}