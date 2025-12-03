using Abp.Domain.Repositories;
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
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Org.BouncyCastle.Bcpg;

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
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<ChecklistQuestion, int> _lookup_checklistQuestionRepository;
        private readonly IRepository<OrganizationProcess, int> _lookup_organizationProcessRepository;
        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;

        public AuditReportViewComponent(IInternalAuditSchedulesAppService internalAuditSchedulesAppService,IRepository<OrganizationProcess, int> lookup_organizationProcessRepository,IRepository<ChecklistQuestion, int> lookup_checklistQuestionRepository,IStoreProcedureRepository storeProcedureRepository, IRepository<AuditFinding> auditFindingRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository)
        {
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;
            _lookup_organizationProcessRepository = lookup_organizationProcessRepository;
            _lookup_checklistQuestionRepository = lookup_checklistQuestionRepository;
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
            _storeProcedureRepository = storeProcedureRepository;

        }
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId, int Type, bool IsReport = false)
        {
            List<string> data1 = new List<string>();
            List<AuditReport> Ar = new List<AuditReport>();
            ViewBag.Type = Type;
            ViewBag.IsReport = IsReport;
            ViewBag.auditPlanId = auditPlanId;

            var internalAuditSchedules = (from o in await _internalAuditScheduleRepository.GetAllListAsync()
                                          join ia in await _internalAuditPlanRepository.GetAllListAsync() on o.Id equals ia.InternalAuditScheduleId
                                          join iac in await _internalAuditPlanChecklistRepository.GetAllListAsync() on ia.Id equals iac.InternalAuditPlanId into ps2
                                          from iac in ps2.DefaultIfEmpty()


                                          let InternalAuditPlans = ObjectMapper.Map<InternalAuditPlanDto>(ia)
                                          //   let Department = ObjectMapper.Map<InternalAuditPlanChecklistDto>(o1)
                                          //  let Criteria= ObjectMapper.Map<InternalAuditPlanChecklistDto>(o1)
                                          where ia.Id == auditPlanId
                                          select new GetInternalAuditScheduleForViewDto()
                                          {
                                              InternalAuditSchedule = new InternalAuditScheduleDto
                                              {
                                                 // AuditType = AuditTypeName(o.AuditTypeId),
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
                                                  Procedure = o.Procedure,
                                                  Control = o.Control,
                                                  Metrics = o.Metrics,
                                                  Improvement = o.Improvement,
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
            internalAuditSchedules.AuditCriteria = string.Join(", ", GetCriteria(internalAuditSchedules.InternalAuditSchedule.Id).Result);
            internalAuditSchedules.OrganizationUnit = string.Join(", ", GetDepartments(internalAuditSchedules.InternalAuditSchedule.Id).Result);
            internalAuditSchedules.Auditor = GetAuditors(auditPlanId).Result;
            internalAuditSchedules.AuditTeam = GetAuditTeams(auditPlanId).Result;
            internalAuditSchedules.LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync();
            ViewData["Detail"] = internalAuditSchedules;



            var queryResult = (from o in await _auditFindingRepository.GetAllListAsync()
                               join o1 in await _lookup_checklistQuestionRepository.GetAllListAsync() on o.ChecklistQuestionId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()
                               join o2 in await _lookup_organizationProcessRepository.GetAllListAsync() on o.OrganizationProcessId equals o2.Id into j2
                               from s2 in j2.DefaultIfEmpty()
                               join o3 in await _organizationUnitRepository.GetAllListAsync() on o.OrganizationUnitId equals o3.Id into j3
                               from s3 in j3.DefaultIfEmpty()
                               join o4 in await _ltAuditCriteriaRepository.GetAllListAsync() on o.Standard equals o4.Id into j4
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
                    NCStatement = x.o.NCStatement,

                    Finding = x.o.Finding,
                    Evidence = x.o.Evidence,
                    FilePath = x.o.FilePath,
                    Classification = x.o.Classification,
                    InternalAuditPlanId = x.o.InternalAuditPlanId,
                   ChecklistQuestionId=x.o.ChecklistQuestionId,
                    OrganizationProcessId= x.s2== null ? 0 : x.s2.Id,
                    OrganizationUnitId= x.s3 == null ? 0 : x.s3.Id,
                    Id = x.o.Id
                },
                ChecklistQuestionQuestion = x.s1?.Question ?? "",
                OrganizationProcessOrganizationProcessName = x.s2?.OrganizationProcessName ?? "",
                OrganizationUnitDisplayName = x.s3?.DisplayName ?? "",
                AuditCriteriaName = x.s4?.AuditCriteriaName ?? "",
                MyFiles = await _internalAuditSchedulesAppService.GetFilesInSubfolder("AuditPlan/" + x.o.InternalAuditPlanId + "/" + x.o.ChecklistQuestionId)
            }).ToList();


            var findings = await Task.WhenAll(findingsTasks);
            ViewBag.findings = findings.ToList();
            ViewBag.findingCount1 = findings.Count(c => c.AuditFinding.Classification == 1);
            ViewBag.findingCount2 = findings.Count(c => c.AuditFinding.Classification == 2);
            ViewBag.findingCount3 = findings.Count(c => c.AuditFinding.Classification == 3);
            ViewBag.findingCount4 = findings.Count(c => c.AuditFinding.Classification == 4);
            if (Type == 1)
            {

                //var data2 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                //             join cm in await _checklistMastersRepository.GetAllListAsync() on acl.ChecklistId equals cm.ChecklistDetailId 
                //             join sl in await _checklistSubClauseRepository.GetAllListAsync() on cm.Id equals sl.ChecklistMasterId 
                //             join ql in await _checklistQuestionRepository.GetAllListAsync() on sl.Id equals ql.ChecklistSubClauseId 
                //             join aq in await _auditQuestionRepository.GetAllListAsync() on ql.Id equals aq.QuestionId
                //             where acl.InternalAuditPlanId == auditPlanId
                //             group new { cm, sl, aq } by new { checklistsubId = sl.Id, description = aq == null ? null : aq.Description, questionId = ql.Id, question = ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause, Finding = aq == null ? null : aq.FindingId } into grp
                //             orderby grp.Key.checklistsubId
                //             select new
                //             {
                //                 Count = grp.Count(),
                //                 Name = grp.Key.checklistclause,
                //                 Id = grp.Key.checllistid,
                //                 Description = grp.Key.description,
                //                 Question = grp.Key.question,
                //                 QuestionId= grp.Key.questionId,
                //                 finding = grp.Key.Finding,
                //                 SubName = grp.Key.checklistsub,
                //                 SubId = grp.Key.checklistsubId
                //             }
                //                    ).ToList();
                var parameters = new SqlParameter[] {
                new  SqlParameter("@PlanId", auditPlanId)
            };
                var data2 = await _storeProcedureRepository.GetStoreProcedureService("AuditReportByClause", parameters);

                var data20 = data2.GroupBy(c => new { c.SubName }).ToList();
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
                ViewBag.MainClause = data31;
                ViewBag.MainClausePer = data21;
                var total = data2.Where(c => c.finding == 1 || c.finding == 2).Count();
                var f3 = data2.Where(c => c.finding == 1).Count();

                var f3count = (f3 * 100) / total;
                ViewBag.C = f3count;
                foreach (var itm2 in data26)
                {
                    AuditReport Ars = new AuditReport();
                    Ars.MasterTitle = itm2.Key.Name;
                    Ars.Id = itm2.Key.Id;
                    Ars.SubClasue = new List<SubClasue>();
                    var subdata = itm2.GroupBy(c => new { c.SubName, c.SubId }).ToList();
                    foreach (var itm in subdata)
                    {
                        int count = 0;
                        int f1count = 0;
                        int f2count = 0;
                        List<Percentage> Q = new List<Percentage>();
                        SubClasue S1 = new SubClasue();
                        S1.Description = itm.Key.SubName;
                        S1.SId = itm.Key.SubId;
                        foreach (var itm1 in itm)
                        {
                            Percentage Q1 = new Percentage();

                            Q1.Question = itm1.Question;
                            Q1.Description = itm1.Description;
                            Q1.QuestionId = itm1.QuestionId;
                            Q1.CreatorUserId = itm1.QCreator;
                            Q1.AuditfindingId = itm1.auditfindingId;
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
                        S1.Question = new List<Percentage>();
                        S1.Question.AddRange(Q);

                        if (count != 0)
                        {
                            S1.CPercentage = (f1count * 100) / count;
                            S1.NPercentage = (f2count * 100) / count;
                            Ars.SubClasue.Add(S1);

                        }
                    }
                    Ar.Add(Ars);

                }
                //IEnumerable<dynamic> finding = (from o1 in await _auditFindingRepository.GetAllListAsync()
                //                                join o2 in await _organizationUnitRepository.GetAllListAsync() on o1.OrganizationUnitId equals o2.Id
                //                                join o3 in await _ltAuditCriteriaRepository.GetAllListAsync() on o1.Standard equals o3.Id

                //                                where o1.InternalAuditPlanId == auditPlanId
                //                                select new
                //                                {
                //                                    Id = o1.Id,
                //                                    ChecklistQuestionId = o1.ChecklistQuestionId,
                //                                    InternalAuditPlanId = o1.InternalAuditPlanId,
                //                                    Requirement = o1.Requirement,
                //                                    Standard = o3.AuditCriteriaName,
                //                                    Finding = o1.Finding,
                //                                    Evidence = o1.Evidence,
                //                                    Classification = o1.Classification,

                //                                    ClassificationName = o1.Classification == 1 ? "Major" : o1.Classification == 2 ? "Minor" : "",
                //                                    OrganizationUnitId = o2.DisplayName,
                //                                }).AsEnumerable().Select(c => c.ToExpando());
                ////where f.InternalAuditPlanId == auditPlanId
                ////group new { f } by new {
                ////    classification = f.Classification, 
                ////    afId=f.Id,
                ////    afQid=f.ChecklistQuestionId
                ////} into grp
                ////select new
                ////{
                ////    Count=grp.Count(),
                ////    afId = grp.Key.afId,
                ////    afQid = grp.Key.afQid,
                ////    classification = grp.Key.classification
                ////}).AsEnumerable().Select(c => c.ToExpando());
                //ViewBag.finding = finding;
                //ViewBag.finding1 = finding.Where(c => c.Classification == 1).Count();
                //ViewBag.finding2 = finding.Where(c => c.Classification == 2).Count();
                //ViewBag.finding3 = finding.Where(c => c.Classification == 3).Count();
                //ViewBag.finding4 = finding.Where(c => c.Classification == 4).Count();

            }
            else
            {


                var parameters = new SqlParameter[] {
                new  SqlParameter("@PlanId", auditPlanId)
            };
                var data2 = await _storeProcedureRepository.GetStoreProcedureService("AuditReportByProcess", parameters);

                var data20 = data2.GroupBy(c => new { c.SubName }).ToList();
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
                ViewBag.MainClause = data31;
                ViewBag.MainClausePer = data21;
                var total = data2.Where(c => c.finding == 1 || c.finding == 2).Count();
                var f3 = data2.Where(c => c.finding == 1).Count();

                var f3count = (f3 * 100) / total;
                ViewBag.C = f3count;
                foreach (var itm2 in data26)
                {
                    AuditReport Ars = new AuditReport();
                    Ars.MasterTitle = itm2.Key.Name;
                    Ars.Id = itm2.Key.Id;
                    Ars.SubClasue = new List<SubClasue>();
                    var subdata = itm2.GroupBy(c => new { c.SubName, c.SubId }).ToList();
                    foreach (var itm in subdata)
                    {
                        int count = 0;
                        int f1count = 0;
                        int f2count = 0;
                        List<Percentage> Q = new List<Percentage>();
                        SubClasue S1 = new SubClasue();
                        S1.Description = itm.Key.SubName;
                        S1.SId = itm.Key.SubId;
                        foreach (var itm1 in itm)
                        {
                            Percentage Q1 = new Percentage();

                            Q1.Question = itm1.Question;
                            Q1.Description = itm1.Description;
                            Q1.QuestionId = itm1.QuestionId;
                            Q1.CreatorUserId = itm1.QCreator;
                            Q1.AuditfindingId = itm1.auditfindingId;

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
                        S1.Question = new List<Percentage>();
                        S1.Question.AddRange(Q);

                        if (count != 0)
                        {
                            S1.CPercentage = (f1count * 100) / count;
                            S1.NPercentage = (f2count * 100) / count;
                            Ars.SubClasue.Add(S1);

                        }
                    }
                    Ar.Add(Ars);

                }


                //IEnumerable<dynamic> finding = (from o1 in await _auditFindingRepository.GetAllListAsync()
                //                                join o2 in await _organizationUnitRepository.GetAllListAsync() on o1.OrganizationUnitId equals o2.Id
                //                                join o3 in await _ltAuditCriteriaRepository.GetAllListAsync() on o1.Standard equals o3.Id

                //                                where o1.InternalAuditPlanId == auditPlanId
                //                                select new
                //                                {
                //                                    Id = o1.Id,
                //                                    ChecklistQuestionId = o1.ChecklistQuestionId,
                //                                    InternalAuditPlanId = o1.InternalAuditPlanId,
                //                                    Requirement = o1.Requirement,
                //                                    Standard = o3.AuditCriteriaName,
                //                                    Finding = o1.Finding,
                //                                    Evidence = o1.Evidence,
                //                                    Classification = o1.Classification,

                //                                    ClassificationName = o1.Classification == 1 ? "Major" : o1.Classification == 2 ? "Minor" : "",
                //                                    OrganizationUnitId = o2.DisplayName,
                //                                }).AsEnumerable().Select(c => c.ToExpando());
                //// group new { f } by new
                //// {
                ////     classification = f.Classification,
                ////     afId = f.Id,
                ////     afQid = f.ChecklistQuestionId
                //// } into grp
                //// select new 
                ////{
                ////     Count = grp.Count(),
                ////     afId = grp.Key.afId,
                ////     afQid = grp.Key.afQid,
                ////     classification = grp.Key.classification
                //// }).AsEnumerable().Select(c=>c.ToExpando());

                ////  dynamic o = new ExpandoObject();
                ////  o.finding = finding;
                //ViewBag.finding = finding;
                //ViewBag.finding1 = finding.Where(c => c.Classification == 1).Count();
                //ViewBag.finding2 = finding.Where(c => c.Classification == 2).Count();
                //ViewBag.finding3 = finding.Where(c => c.Classification == 3).Count();
                //ViewBag.finding4 = finding.Where(c => c.Classification == 4).Count();
            }


            ViewData["Data"] = Ar;

            return await Task.FromResult((IViewComponentResult)View());
        }
        public class Percentage
        {
            public int? Compliant { get; set; }
            public string Question { get; set; }
            public int? QuestionId { get; set; }

            public string Description { get; set; }
            public long CreatorUserId { get; set; }
            public int AuditfindingId { get; set; }


        }
        public class SubClasue
        {
            public int? SId { get; set; }

            public string Description { get; set; }
            public List<Percentage> Question { get; set; }
            public int CPercentage { get; set; }
            public int NPercentage { get; set; }

        }
        public class AuditReport
        {
            public List<SubClasue> SubClasue { get; set; }
            public string MasterTitle { get; set; }
            public int? Id { get; set; }


        }
    //    public static string AuditTypeName(int id)
    //    {
    //        var AuditTypeList = new List<LTAuditType>
    //         {
    //    new LTAuditType { Id = 1, AuditTypeName = "Internal Audit" },
    //    new LTAuditType { Id = 2, AuditTypeName = "Operational Audit" },
    //    new LTAuditType { Id = 3, AuditTypeName = "Financial Audit" },
    //    new LTAuditType { Id = 4, AuditTypeName = "Supply Chain Audit" },
    //    new LTAuditType { Id = 5, AuditTypeName = "Customer Audit" },
    //    new LTAuditType { Id = 6, AuditTypeName = "External Audit" },

    //};
    //        string AuditTypeName = AuditTypeList.Where(c => c.Id == id).Select(c => c.AuditTypeName).FirstOrDefault();
    //        return AuditTypeName;
    //    }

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
