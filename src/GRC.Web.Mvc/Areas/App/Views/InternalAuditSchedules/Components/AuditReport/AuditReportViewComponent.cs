using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using ChartJSCore.Models;
using GRC.InternalAudit;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GRC.LookUps;
using Abp.Organizations;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditReport
{
    public class AuditReportViewComponent : GRCViewComponent
    {
        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IPerRequestSessionCache _sessionCache;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;

        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
        private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;

        public AuditReportViewComponent(IRepository<AuditFinding> auditFindingRepository,IPerRequestSessionCache sessionCache,IRepository<User, long> userRepository,IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository,IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository,IRepository<LTAuditCriteria> ltAuditCriteriaRepository,IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<LTAuditType> ltAuditTypeRepository,IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository,IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IRepository<ChecklistMaster> checklistMastersRepository,IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository)
        {
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
            _ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _ltAuditTypeRepository = ltAuditTypeRepository;
            _internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
             _checklistMastersRepository = checklistMastersRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistDetailRepository = checklistDetailRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
             _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _userRepository = userRepository;
            _sessionCache = sessionCache;
            _auditFindingRepository = auditFindingRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId, int Type,bool IsReport = false)
        {
            List<string> data1 = new List<string>();
            List<AuditReport> Ar = new List<AuditReport>();
            ViewBag.Type = Type;
            ViewBag.IsReport = IsReport;

            var internalAuditSchedules = (from o in await _internalAuditScheduleRepository.GetAllListAsync()
                                         join ia in await _internalAuditPlanRepository.GetAllListAsync() on o.Id equals ia.InternalAuditScheduleId into ps1
                                         from ia in ps1.DefaultIfEmpty()
                                         join iac in await _internalAuditPlanChecklistRepository.GetAllListAsync() on ia.Id equals iac.InternalAuditPlanId into ps2
                                         from iac in ps2.DefaultIfEmpty()
                                      //   join o1  in await _internalAuditScheduleDepartmentsRepository.GetAllListAsync() on o.Id equals o1.InternalAuditScheduleId
                                         //join o2 in await _organizationUnitRepository.GetAllListAsync() on o1.OrganizationUnitId equals o2.Id
                                      //   join o3 in await _internalAuditScheduleAuditCriteriasRepository.GetAllListAsync() on o.Id equals o3.InternalAuditScheduleId
                                        //  join o2 in await _internalAuditPlanAuditorRepository.GetAllListAsync() on ai.equals o2.Id

                                        //  join o4 in await _ltAuditCriteriaRepository.GetAllListAsync() on o3.LTAuditCriteriaId equals o4.Id
                                          // let Department = o2.DisplayName.ToList()
                                          //let Criteria =      o4.AuditCriteriaName.ToList()

                                          let InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia)
                                         //   let Department = ObjectMapper.Map<InternalAuditPlanChecklistDto>(o1)
                                         //  let Criteria= ObjectMapper.Map<InternalAuditPlanChecklistDto>(o1)
                                       where ia.Id==auditPlanId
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
                                                 Confidentiality=o.Confidentiality,
                                                 AuditSummary=o.AuditSummary,
                                                 Objective=o.Objective,
                                                 Observation=o.Observation,
                                                 
                                             },
                                             //AuditCriteria = await _ltAuditCriteriaRepository.GetAllListAsync()//where(o1.Id == o3.Id) select o1.AuditCriteriaName).ToList(),
                                             //OrganizationUnits = GetCriteria(o.Id),
                                             InternalAuditPlan = InternalAuditPlans,
                                             //LTAuditCriteria = new LTAuditCriteriaDto
                                             //{
                                             // AuditCriteriaName = (from o1 in _ltAuditCriteriaRepository.GetAll() where (o1.Id == o2.LTAuditCriteriaId) select o1.AuditCriteriaName).FirstOrDefault()
                                             //},
                                             //OrganizationUnit = new OrganizationUnitDto
                                             //{
                                             // DisplayName = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o1.Id select o1.DisplayName).FirstOrDefault()
                                             //}

                                         }).FirstOrDefault();
            internalAuditSchedules.AuditCriteria = string.Join(", ", GetCriteria(internalAuditSchedules.InternalAuditSchedule.Id).Result) ;
            internalAuditSchedules.OrganizationUnit = string.Join(", ", GetDepartments(internalAuditSchedules.InternalAuditSchedule.Id).Result);
            internalAuditSchedules.Auditor =  GetAuditors(auditPlanId).Result;
            internalAuditSchedules.AuditTeam =  GetAuditTeams(auditPlanId).Result;
            internalAuditSchedules.LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync();
            ViewData["Detail"] = internalAuditSchedules;
             ViewBag.auditPlanId= auditPlanId;
            if (Type == 1)
            {
                var data2 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                             join cm in await _checklistMastersRepository.GetAllListAsync() on acl.ChecklistId equals cm.ChecklistDetailId into ps1
                             from cm in ps1.DefaultIfEmpty()
                             join sl in await _checklistSubClauseRepository.GetAllListAsync() on cm.Id equals sl.ChecklistMasterId into ps2
                             from sl in ps2.DefaultIfEmpty()
                             join ql in await _checklistQuestionRepository.GetAllListAsync() on sl.Id equals ql.ChecklistSubClauseId into ps4
                             from ql in ps4.DefaultIfEmpty()
                             join aq in await _auditQuestionRepository.GetAllListAsync() on ql.Id equals aq.QuestionId into ps3
                             from aq in ps3.DefaultIfEmpty()
                             where acl.InternalAuditPlanId == auditPlanId
                             group new { cm, sl, aq } by new { checklistsubId = sl.Id, description = aq == null ? null : aq.Description, questionId = ql.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause, Finding = aq == null ? null : aq.FindingId } into grp
                             orderby grp.Key.checklistsubId
                             select new
                             {
                                 Count = grp.Count(),
                                 Name = grp.Key.checklistclause,
                                 Id = grp.Key.checllistid,
                                 Description = grp.Key.description,
                                 Question = grp.Key.question,
                                 QuestionId= grp.Key.questionId,
                                 finding = grp.Key.Finding,
                                 SubName = grp.Key.checklistsub,
                                 SubId = grp.Key.checklistsubId
                             }
                                    ).ToList();

                var data20 = data2.GroupBy(c => new { c.SubName }).ToList();
                var data26 = data2.GroupBy(c => c.Name).ToList();
                var data21 = new List<double?>();
                var data31 = new List<string>();
                foreach (var itm in data26)
                {
                    int count = 0;
                    int fcount = 0;
                    data31.Add(itm.Key);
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
                ViewBag.MainClause = data31;
                ViewBag.MainClausePer = data21;
                var total = data2.Where(c => c.finding == 1 || c.finding == 2).Count();
                var f3 = data2.Where(c => c.finding == 1).Count();

                var f3count = (f3 * 100) / total;
                ViewBag.C = f3count;
                foreach (var itm in data20)
                {
                    int count = 0;
                    int f1count = 0;
                    int f2count = 0;
                    AuditReport Ars = new AuditReport();
                    List<Percentage> Q = new List<Percentage>();

                    Ars.SubCaluse = itm.Key.SubName;

                    foreach (var itm1 in itm)
                    {
                        Percentage Q1 = new Percentage();

                        Q1.Question = itm1.Question;
                        Q1.Description = itm1.Description;
                        Q1.QuestionId = itm1.QuestionId;

                        Q1.Compliant = itm1.finding == null ? 0 : itm1.finding;
                        if (itm1.finding == 1 || itm1.finding == 2)
                        {
                            count += itm1.Count;
                        }

                        if (itm1.finding != null && itm1.finding == 1)
                        {
                            f1count += itm1.Count;
                        }
                        Q.Add(Q1);
                        if (itm1.finding != null && itm1.finding == 2)
                        {
                            f2count += itm1.Count;
                        }
                    }
                    Ars.Question = new List<Percentage>();
                    Ars.Question.AddRange(Q);
                    if (count != 0)
                    {
                        Ars.CPercentage = (f1count * 100) / count;
                        Ars.NPercentage = (f2count * 100) / count;
                   
                    Ar.Add(Ars);
                    }
                }

                IEnumerable<dynamic> finding = (from o1 in await _auditFindingRepository.GetAllListAsync()
                                                join o2 in await _organizationUnitRepository.GetAllListAsync() on o1.OrganizationUnitId equals o2.Id
                                                join o3 in await _ltAuditCriteriaRepository.GetAllListAsync() on o1.Standard equals o3.Id

                                                where o1.InternalAuditPlanId == auditPlanId
                                                select new
                                                {
                                                    Id=o1.Id,
                                                    ChecklistQuestionId = o1.ChecklistQuestionId,
                                                    InternalAuditPlanId = o1.InternalAuditPlanId,
                                                    Requirement = o1.Requirement,
                                                    Standard = o3.AuditCriteriaName,
                                                    Finding = o1.Finding,
                                                    Evidence = o1.Evidence,
                                                    Classification = o1.Classification,

                                                    ClassificationName = o1.Classification == 1 ? "Major" : o1.Classification == 2 ? "Minor" : "",
                                                    OrganizationUnitId = o2.DisplayName,
                                                }).AsEnumerable().Select(c => c.ToExpando());
                //where f.InternalAuditPlanId == auditPlanId
                //group new { f } by new {
                //    classification = f.Classification, 
                //    afId=f.Id,
                //    afQid=f.ChecklistQuestionId
                //} into grp
                //select new
                //{
                //    Count=grp.Count(),
                //    afId = grp.Key.afId,
                //    afQid = grp.Key.afQid,
                //    classification = grp.Key.classification
                //}).AsEnumerable().Select(c => c.ToExpando());
                ViewBag.finding = finding;
                ViewBag.finding1 = finding.Where(c => c.Classification == 1).Count();
                ViewBag.finding2 = finding.Where(c => c.Classification == 2).Count();
                ViewBag.finding3 = finding.Where(c => c.Classification == 3).Count();
                ViewBag.finding4 = finding.Where(c => c.Classification == 4).Count();

            }
            else
            {
              
                
                var data2 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                             join cm in await _checklistMastersRepository.GetAllListAsync() on acl.ChecklistId equals cm.ChecklistDetailId 
                             join sl in await _checklistSubClauseRepository.GetAllListAsync() on cm.Id equals sl.ChecklistMasterId 
                             join ql in await _checklistQuestionRepository.GetAllListAsync() on sl.Id equals ql.ChecklistSubClauseId 
                             join clr in await _checklistQuestionOrganizationProcessRepository.GetAllListAsync() on ql.Id equals clr.ChecklistQuestionId 
                             join aq in await _auditQuestionRepository.GetAllListAsync() on clr.ChecklistQuestionId equals aq.QuestionId into ps3
                             from aq in ps3.DefaultIfEmpty()

                             where acl.InternalAuditPlanId == auditPlanId
                             group new { cm, sl, aq } by new { checklistsubId = sl.Id, description = aq == null ? null : aq.Description, questionId = ql.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause, Finding = aq == null ? null : aq.FindingId } into grp
                             orderby grp.Key.checklistsubId
                             select new
                             {
                                 Count = grp.Count(),
                                 Name = grp.Key.checklistclause,
                                 Id = grp.Key.checllistid,
                                 Description = grp.Key.description,
                                 Question = grp.Key.question,
                                 QuestionId = grp.Key.questionId,
                                 finding = grp.Key.Finding,
                                 SubName = grp.Key.checklistsub,
                                 SubId = grp.Key.checklistsubId
                             }
                                  ).ToList();

                var data20 = data2.GroupBy(c => new { c.SubName }).ToList();
                var data26 = data2.GroupBy(c => c.Name).ToList();
                var data21 = new List<double?>();
                var data31 = new List<string>();
                foreach (var itm in data26)
                {
                    int count = 0;
                    int fcount = 0;
                    data31.Add(itm.Key);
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
                ViewBag.MainClause = data31;
                ViewBag.MainClausePer = data21;
                var total = data2.Where(c => c.finding == 1 || c.finding == 2).Count();
                var f3 = data2.Where(c => c.finding == 1).Count();

                var f3count = (f3 * 100) / total;
                ViewBag.C = f3count;
                foreach (var itm in data20)
                {
                    int count = 0;
                    int f1count = 0;
                    int f2count = 0;
                    AuditReport Ars = new AuditReport();
                    List<Percentage> Q = new List<Percentage>();

                    Ars.SubCaluse = itm.Key.SubName;

                    foreach (var itm1 in itm)
                    {
                        Percentage Q1 = new Percentage();

                        Q1.Question = itm1.Question;
                        Q1.Description = itm1.Description;
                        Q1.QuestionId = itm1.QuestionId;
                        Q1.Compliant = itm1.finding == null ? 0 : itm1.finding;
                        if (itm1.finding == 1 || itm1.finding == 2)
                        {
                            count += itm1.Count;
                        }
                        if (itm1.finding != null && itm1.finding == 1)
                        {
                            f1count += itm1.Count;
                        }
                        Q.Add(Q1);
                        if (itm1.finding != null && itm1.finding == 2)
                        {
                            f2count += itm1.Count;
                        }
                    }
                    Ars.Question = new List<Percentage>();
                    Ars.Question.AddRange(Q);
                    if (count != 0)
                    {
                        Ars.CPercentage = (f1count * 100) / count;
                        Ars.NPercentage = (f2count * 100) / count;

                        Ar.Add(Ars);
                    }
                    
                }

                IEnumerable<dynamic> finding = (from o1 in await _auditFindingRepository.GetAllListAsync()
                                                join o2 in await _organizationUnitRepository.GetAllListAsync() on o1.OrganizationUnitId equals o2.Id
                                                join o3 in await _ltAuditCriteriaRepository.GetAllListAsync() on o1.Standard equals o3.Id

                                                where o1.InternalAuditPlanId == auditPlanId
                                                select new
                                                {
                                                    Id = o1.Id,
                                                    ChecklistQuestionId = o1.ChecklistQuestionId,
                                                    InternalAuditPlanId = o1.InternalAuditPlanId,
                                                    Requirement = o1.Requirement,
                                                    Standard = o3.AuditCriteriaName,
                                                    Finding = o1.Finding,
                                                    Evidence = o1.Evidence,
                                                    Classification = o1.Classification,

                                                    ClassificationName = o1.Classification == 1 ? "Major" : o1.Classification == 2 ? "Minor" : "",
                                                    OrganizationUnitId = o2.DisplayName,
                                                }).AsEnumerable().Select(c => c.ToExpando());
                // group new { f } by new
                // {
                //     classification = f.Classification,
                //     afId = f.Id,
                //     afQid = f.ChecklistQuestionId
                // } into grp
                // select new 
                //{
                //     Count = grp.Count(),
                //     afId = grp.Key.afId,
                //     afQid = grp.Key.afQid,
                //     classification = grp.Key.classification
                // }).AsEnumerable().Select(c=>c.ToExpando());

                //  dynamic o = new ExpandoObject();
                //  o.finding = finding;
                ViewBag.finding = finding;
                ViewBag.finding1 = finding.Where(c => c.Classification == 1).Count();
                ViewBag.finding2 = finding.Where(c => c.Classification == 2).Count();
                ViewBag.finding3 = finding.Where(c => c.Classification == 3).Count();
                ViewBag.finding4 = finding.Where(c => c.Classification == 4).Count();
            }

            //  var data1 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
            //               join aq in await _auditQuestionRepository.GetAllListAsync() on acl.Id equals aq.InternalAuditPlanChecklistId
            //               where acl.InternalAuditPlanId == auditPlanId
            //               group aq by aq.FindingId into bGroup
            //               orderby bGroup.Key
            //               select new
            //               {
            //                   Count = bGroup.Count(),
            //                   Finding = bGroup.Key
            //               }
            //                        ).ToList();
            //  var total = data1.Where(c => c.Finding == 1 || c.Finding == 2).Select(c => c.Count);
            //  var f1count = (data1[0].Count * 100) / total.Sum();
            //  var f2count = (data1[1].Count * 100) / total.Sum();
            //  ViewBag.C = f1count;
            //  ViewBag.N = f2count;

            //  Chart chart = new Chart();
            //  chart.Type = Enums.ChartType.Pie;
            //  var listper =new List<Percentage>()
            //  { 
            // new Percentage() {Percent= f1count.ToString()+" %" },
            //new Percentage() {Percent= f2count.ToString()+" %" },


            //  };

            //  Data data = new Data();
            //  data.Labels = new List<string>() { "Compliant", "Non-Compliant" };
            //  var list = new List<double?>() { f1count, f2count };
            //  PieDataset dataset = new PieDataset()
            //  {
            //      Label = "My dataset",
            //      BackgroundColor = new List<ChartColor>() {
            //          ChartColor.FromHexString("#8fce00"),
            //          ChartColor.FromHexString("#cc0000"),
            //      },
            //      HoverBackgroundColor = new List<ChartColor>() {
            //          ChartColor.FromHexString("#8fce00"),
            //          ChartColor.FromHexString("#cc0000"),
            //      },
            //      Data = (List<double?>)list,

            //  };

            //  data.Datasets = new List<Dataset>();
            //  data.Datasets.Add(dataset);
            //  data.PluginDynamic = new Dictionary<string, object>() { { "plugins", listper } };

            //  chart.Data = data;
              ViewData["Data"] = Ar;

            return await Task.FromResult((IViewComponentResult)View());
        }
        public class Percentage 
        {
            public int? Compliant { get; set; }
            public string Question { get; set; }
            public int? QuestionId { get; set; }

            public string Description { get; set; }

        }
        public class AuditReport
        {
            public List<Percentage> Question { get; set; }
            public string SubCaluse { get; set; }
            public int CPercentage { get; set; }
            public int NPercentage { get; set; }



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

            var User = ObjectMapper.Map<List<UserListDto>>((from o1 in await _internalAuditPlanAuditorRepository.GetAllListAsync()
                                                        join o2 in await _userRepository.GetAllListAsync() on o1.AuditorId equals o2.Id
                                                        where o1.InternalAuditPlanId == id
                                                        select o2).ToList());
            return User;
        }
        public async Task<List<UserListDto>> GetAuditTeams(int id)
        {

            var User = ObjectMapper.Map<List<UserListDto>>((from o1 in await _internalAuditPlanAuditTeamRepository.GetAllListAsync()
                                                        join o2 in await _userRepository.GetAllListAsync() on o1.AuditTeamId equals o2.Id
                                                        where o1.InternalAuditPlanId == id
                                                        select o2).ToList());
            return User;
        }
        public async Task<List<string>> GetDepartments(int id)
        {

            var DepartmentsName = (from o1 in await _internalAuditScheduleDepartmentsRepository.GetAllListAsync()
                                   join o2 in await _organizationUnitRepository.GetAllListAsync() on o1.OrganizationUnitId equals o2.Id
                                   where o1.InternalAuditScheduleId == id
                                   select o2.DisplayName).ToList();
            return DepartmentsName;
        }
        public async Task<List<string>> GetCriteria(int id)
        {

            var AuditCriteriaName = (from o1 in await _internalAuditScheduleAuditCriteriasRepository.GetAllListAsync()
                                     join o2 in await _ltAuditCriteriaRepository.GetAllListAsync() on o1.LTAuditCriteriaId equals o2.Id
                                     where o1.InternalAuditScheduleId == id
                                     select o2.AuditCriteriaName).ToList();
            return AuditCriteriaName;
        }

        //public string ReportFormat()
        //{
        //   var html=


        //    return html;
        //}
    }


    public static class Extensions
    {
        public static ExpandoObject ToExpando(this object anonymousObject)
        {
            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(anonymousObject);
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (var item in anonymousDictionary)
                expando.Add(item);
            return (ExpandoObject)expando;
        }
    }
}
