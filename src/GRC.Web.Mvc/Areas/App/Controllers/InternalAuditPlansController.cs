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

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlans)]
    public class InternalAuditPlansController : GRCControllerBase
    {
        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;

        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<LTAuditType, int> _lookup_ltAuditTypeRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;

        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;

        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;

        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;

        public InternalAuditPlansController(IRepository<Role> roleRepository,IRepository<UserRole, long> userRoleRepository,IRepository<AuditQuestion> auditQuestionRepository,IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository,IRepository<ChecklistSubClause> checklistSubClauseRepository,IRepository<ManagementSystemType> managementSystemTypeRepository,IRepository<ChecklistMaster> checklistMastersRepository,IRepository<InternalAuditActivity> internalAuditActivityRepository,IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<User, long> userRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, IInternalAuditPlansAppService internalAuditPlansAppService, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<LTAuditType, int> lookup_ltAuditTypeRepository)
        {
            _internalAuditActivityRepository = internalAuditActivityRepository;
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
                                         let Criteria = from o1 in _internalAuditScheduleAuditCriteriasRepository.GetAll()
                                                        join o2 in _ltAuditCriteriaRepository.GetAll() on o1.LTAuditCriteriaId equals o2.Id
                                                        where o.Id == o1.InternalAuditScheduleId
                                                        select o2.AuditCriteriaName
                                         let InternalAuditPlans = _internalAuditPlanRepository.GetAll().Where(c=>c.InternalAuditScheduleId==o.Id).Select(c=>c.Id.ToString())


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

        [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditPlans_Create, AppPermissions.Pages_InternalAuditPlans_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id, int? InternalAuditScheduleId)
        {
            GetInternalAuditPlanForEditOutput getInternalAuditPlanForEditOutput;
            GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput = null;
            List<InternalAuditActivityDto> getInternalAuditActivityForEditOutput =null;
            List<OrganizationUnit> OrganizationUnits = null;
            List<LTAuditCriteriaLTAuditTypeLookupTableDto> AuditCriterias = null;
            List<long> MemberedOrganizationUnits = null;
            List<int> MemberedAuditCriteria = null;
            List<long> MemberedAuditor = null;
            List<long> MemberedAuditTeam = null;
            List<User> Auditor = null;
            List<User> AuditTeam = null;
            if (id.HasValue)
            {
                getInternalAuditPlanForEditOutput = await _internalAuditPlansAppService.GetInternalAuditPlanForEdit(new EntityDto { Id = (int)id });
                getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)getInternalAuditPlanForEditOutput.InternalAuditPlan.InternalAuditScheduleId });

                getInternalAuditActivityForEditOutput = ObjectMapper.Map<List<InternalAuditActivityDto>>((from a in _internalAuditActivityRepository.GetAll()
                                                              where a.InternalAuditPlanId == id
                                                              select a).ToList());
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
                OrganizationUnits = _organizationUnitRepository.GetAllList();
                AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
                                 // join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
                                  where o.LTAuditTypeId == getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId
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
                MemberedAuditor = (from o in _internalAuditPlanAuditorRepository.GetAllList()
                           where o.InternalAuditPlanId== id
                           select (long)o.AuditorId).ToList();

                MemberedAuditTeam = (from o in _internalAuditPlanAuditTeamRepository.GetAllList()
                                     where o.InternalAuditPlanId == id
                                     select (long)o.AuditTeamId).ToList();
                Auditor = (from u in _userRepository.GetAllList()
                           join ur in _userRoleRepository.GetAllList() on u.Id equals ur.UserId
                           join r in _roleRepository.GetAllList() on ur.RoleId equals r.Id
                           where r.Name=="Auditor"
                           select u).ToList();

               // AuditTeam = _userRepository.GetAllList();
            }
            else
            {

                getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)InternalAuditScheduleId });
                OrganizationUnits = _organizationUnitRepository.GetAllList();
                AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
                                 // join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
                                  where o.LTAuditTypeId == getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId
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
                Auditor = (from u in _userRepository.GetAllList()
                           join ur in _userRoleRepository.GetAllList() on u.Id equals ur.UserId
                           join r in _roleRepository.GetAllList() on ur.RoleId equals r.Id
                           where r.Name == "Auditor"
                           select u).ToList();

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
               AllOrganizationUnits = OrganizationUnits,
               AuditCriteria = AuditCriterias,
               MemberedOrganizationUnits = MemberedOrganizationUnits,
               MemberedAuditCriteria = MemberedAuditCriteria,
               Auditor= Auditor,
               AuditTeam= AuditTeam,
               MemberedAuditor= MemberedAuditor,
               MemberedAuditTeam= MemberedAuditTeam,
               InterAuditPlanActivity= getInternalAuditActivityForEditOutput

           };

            return View(viewModel);
        }

        public async Task<PartialViewResult> AddEditQuestion(int id,int ChecklistSubClauseId,string flow="",int CLC=1)
        {
            ChecklistQuestion getChecklistQuestionForEditOutput=null;
            int CLQ = 0;
            int AQ = 0;

            CreateOrEditAuditQuestionDto AuditQ = new CreateOrEditAuditQuestionDto();
            if (flow == "Next")
            {
                 getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id > id) ?? new ChecklistQuestion();
                //if (getChecklistQuestionForEditOutput.Id == 0)
                //{
                //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().FirstOrDefault(c => c.ChecklistSubClauseId > ChecklistSubClauseId) ?? new ChecklistQuestion();
                //    ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId;
                //    CLC = 0;
                //}
                AuditQ = (from aq in _auditQuestionRepository.GetAll()
                          where aq.QuestionId == getChecklistQuestionForEditOutput.Id && aq.ChecklistSubClauseId == ChecklistSubClauseId
                          select new CreateOrEditAuditQuestionDto
                          {
                              Id = aq.Id,
                              Description = aq.Description,
                              FindingId = aq.FindingId,
                              ReportFinding = aq.ReportFinding,
                              FilePath = aq.FilePath,
                              QuestionId = aq.QuestionId,
                              InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
                              ChecklistSubClauseId = aq.ChecklistSubClauseId

                          }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
            }
            else if(flow == "Previous")
            {
                 getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId && c.Id < id).ToList().LastOrDefault() ?? new ChecklistQuestion();
                //if (getChecklistQuestionForEditOutput.Id == 0)
                //{
                //    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId < ChecklistSubClauseId).ToList().LastOrDefault() ?? new ChecklistQuestion();

                //}
                AuditQ = (from aq in _auditQuestionRepository.GetAll()
                          where aq.QuestionId == getChecklistQuestionForEditOutput.Id && aq.ChecklistSubClauseId == ChecklistSubClauseId
                          select new CreateOrEditAuditQuestionDto
                          {
                              Id = aq.Id,
                              Description = aq.Description,
                              FindingId = aq.FindingId,
                              ReportFinding = aq.ReportFinding,
                              FilePath = aq.FilePath,
                              QuestionId = aq.QuestionId,
                              InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
                              ChecklistSubClauseId = aq.ChecklistSubClauseId

                          }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
            }
            else
            {
                if(id==0)
                {
                    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId).FirstOrDefault();
                    if (getChecklistQuestionForEditOutput.Id != 0)
                    {
                        AuditQ = (from aq in _auditQuestionRepository.GetAll()
                                  where aq.QuestionId == getChecklistQuestionForEditOutput.Id && aq.ChecklistSubClauseId == ChecklistSubClauseId
                                  select new CreateOrEditAuditQuestionDto
                                  {
                                      Id = aq.Id,
                                      Description = aq.Description,
                                      FindingId = aq.FindingId,
                                      ReportFinding = aq.ReportFinding,
                                      FilePath = aq.FilePath,
                                      QuestionId = aq.QuestionId,
                                      InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
                                      ChecklistSubClauseId = aq.ChecklistSubClauseId

                                  }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
                    }
                    else {
                        AuditQ = (from aq in _auditQuestionRepository.GetAll()
                                  where aq.QuestionId == id && aq.ChecklistSubClauseId == ChecklistSubClauseId
                                  select new CreateOrEditAuditQuestionDto
                                  {
                                      Id = aq.Id,
                                      Description = aq.Description,
                                      FindingId = aq.FindingId,
                                      ReportFinding = aq.ReportFinding,
                                      FilePath = aq.FilePath,
                                      QuestionId = aq.QuestionId,
                                      InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
                                      ChecklistSubClauseId = aq.ChecklistSubClauseId

                                  }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();
                    }
                }
                else
                {
                    getChecklistQuestionForEditOutput = _checklistQuestionRepository.GetAll().Where(c => c.Id == id && c.ChecklistSubClauseId == ChecklistSubClauseId).FirstOrDefault();
                    AuditQ = (from aq in _auditQuestionRepository.GetAll()
                              where aq.QuestionId == id && aq.ChecklistSubClauseId == ChecklistSubClauseId
                              select new CreateOrEditAuditQuestionDto
                              {
                                  Id = aq.Id,
                                  Description = aq.Description,
                                  FindingId = aq.FindingId,
                                  ReportFinding = aq.ReportFinding,
                                  FilePath = aq.FilePath,
                                  QuestionId = aq.QuestionId,
                                  InternalAuditPlanChecklistId = aq.InternalAuditPlanChecklistId,
                                  ChecklistSubClauseId = aq.ChecklistSubClauseId

                              }).FirstOrDefault() ?? new CreateOrEditAuditQuestionDto();

                }
            }
            CLQ = _checklistQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId).Count();
            AQ= _auditQuestionRepository.GetAll().Where(c => c.ChecklistSubClauseId == ChecklistSubClauseId).Count();

            if (flow == "Next")
            {
                CLC = CLC + 1;
            }
            else if (flow == "Previous")
            {
                CLC = CLC - 1;
            }
            

                if (AuditQ != null)
            {
                var model = new CreateOrEditAuditQuestionViewModel()
                {
                    AuditQuestion = AuditQ,
                    Question = getChecklistQuestionForEditOutput.Question,
                    QuestionId = getChecklistQuestionForEditOutput.Id,
                    ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId,
                    CLQ=CLQ,
                    AQ=AQ,
                    CLC= CLC
                };
                return PartialView(model);
            }
            else
            {
                var model = new CreateOrEditAuditQuestionViewModel()
                {
                    AuditQuestion = AuditQ,
                    Question = getChecklistQuestionForEditOutput.Question,
                    QuestionId = getChecklistQuestionForEditOutput.Id,
                    ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistSubClauseId,

                    CLQ = CLQ,
                    AQ = AQ

                };
                return PartialView(model);
            }
            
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


        public async Task<ActionResult> InternalAuditPlanChecklist(int? auditPlanId,int? checklistId,bool isthere=false)
        {
            
            List<ChecklistMasterDto> ChecklistMaster = null;
            List<ChecklistQuestionDto> ChecklistQuestion = null;
            ChecklistQuestionDto ChecklistQuestionSingle = null;
            ManagementSystemTypeDto ManagementSystemType = new ManagementSystemTypeDto();
            CreateOrEditChecklistDetailDto ChecklistDetail = null;

            List<ChecklistSubClauseDto> ChecklistSubClause = null;
            ChecklistSubClauseDto ChecklistSubClauseSingle = null;
            int icId = 0;
            if(!isthere)
            {
                var AuditCheck = (from ac in _internalAuditPlanChecklistRepository.GetAll()
                                  where ac.InternalAuditPlanId == auditPlanId
                                  select ac).FirstOrDefault();
                if (AuditCheck == null)
                {
                    var IC = new InternalAuditPlanChecklist();
                    IC.InternalAuditPlanId = auditPlanId.Value;
                    IC.ChecklistId = checklistId.Value;
                    if (AbpSession.TenantId != null)
                    {
                        IC.TenantId = (int?)AbpSession.TenantId;
                    }
                    icId = await _internalAuditPlanChecklistRepository.InsertAndGetIdAsync(IC);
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

            //var getInternalAuditPlanForViewDto = await _internalAuditPlansAppService.GetInternalAuditPlanForView(id);

            ChecklistDetail = ObjectMapper.Map<CreateOrEditChecklistDetailDto>(_checklistDetailRepository.Get(checklistId.Value));
            ChecklistMaster = ObjectMapper.Map<List<ChecklistMasterDto>>((from o in _checklistMastersRepository.GetAllList()
                                                                          where o.ChecklistDetailId == checklistId
                                                                          select o).ToList());
             ChecklistDetail.ChecklistMasterList = new List<ChecklistMasterDto>();
             ChecklistDetail.ChecklistMasterList.AddRange(ChecklistMaster);
            for (int i = 0; i < ChecklistMaster.Count; i++)
            {
                if(i==0)
                { 
                ChecklistSubClause = ObjectMapper.Map<List<ChecklistSubClauseDto>>((from o in _checklistSubClauseRepository.GetAllList()
                                                                                    where o.ChecklistMasterId == ChecklistMaster[i].Id
                                                                                    select o).ToList());
                    ChecklistSubClauseSingle = ChecklistSubClause.FirstOrDefault();


                }
                else
                {
                ChecklistSubClause = ObjectMapper.Map<List<ChecklistSubClauseDto>>((from o in _checklistSubClauseRepository.GetAllList()
                                                                                    where o.ChecklistMasterId == ChecklistMaster[i].Id
                                                                                    select o).ToList());
                }
            
           
                ChecklistMaster[i].ChecklistSubClause = new List<ChecklistSubClauseDto>();
                ChecklistMaster[i].ChecklistSubClause.AddRange(ChecklistSubClause);

                ChecklistQuestionSingle = ObjectMapper.Map<ChecklistQuestionDto>((from o in _checklistQuestionRepository.GetAllList()
                                                                                  where o.ChecklistSubClauseId == ChecklistSubClauseSingle.Id
                                                                                  select o).FirstOrDefault());
                ChecklistMaster[0].ChecklistSubClause[0].ChecklistQuestions = new ChecklistQuestionDto();
                ChecklistMaster[0].ChecklistSubClause[0].ChecklistQuestions = ChecklistQuestionSingle;

            }
           

               



           
            
             var viewModel = new CreateOrEditChecklistDetailViewModel()
            {
                ChecklistDetail = ChecklistDetail,
                InternalAuditChecklistId=icId
            };




            return View(viewModel);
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


    }
  
}