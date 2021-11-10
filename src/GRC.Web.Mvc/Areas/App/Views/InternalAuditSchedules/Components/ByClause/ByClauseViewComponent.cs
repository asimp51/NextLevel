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
using static GRC.Web.Areas.App.Controllers.InternalAuditPlansController;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.ByClause
{
    public class ByClauseViewComponent : GRCViewComponent
    {

        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<ChecklistMaster> _checklistMasterRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        public ByClauseViewComponent(IRepository<OrganizationProcess> organizationProcessRepository,IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository,IRepository<ChecklistQuestion> checklistQuestionRepository,IRepository<ChecklistSubClause> checklistSubClauseRepository,IRepository<ChecklistMaster> checklistMasterRepository,IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository)
        {
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _checklistMasterRepository = checklistMasterRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _organizationProcessRepository = organizationProcessRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId, int Type)
        {
            Chart chart = new Chart();
            if (Type == 1)
            {
                var data1 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                             join aq in await _checklistMasterRepository.GetAllListAsync() on acl.ChecklistId equals aq.ChecklistDetailId
                             where acl.InternalAuditPlanId == auditPlanId
                             select aq.MainClauseTitle).ToList();
                var data10 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                              join cm in await _checklistMasterRepository.GetAllListAsync() on acl.ChecklistId equals cm.ChecklistDetailId into ps1
                              from cm in ps1.DefaultIfEmpty()
                              join sl in await _checklistSubClauseRepository.GetAllListAsync() on cm.Id equals sl.ChecklistMasterId into ps2
                              from sl in ps2.DefaultIfEmpty()
                              join aq in await _auditQuestionRepository.GetAllListAsync() on sl.Id equals aq.ChecklistSubClauseId into ps3
                              from aq in ps3.DefaultIfEmpty()
                              where acl.InternalAuditPlanId == auditPlanId
                              group new { cm, sl, aq } by new { checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause, Finding = aq == null ? null : aq.FindingId } into grp
                              orderby grp.Key.checllistid
                              select new
                              {
                                  Count = grp.Count(),
                                  Name = grp.Key.checklistclause,
                                  Id = grp.Key.checllistid,
                                  finding = grp.Key.Finding

                              }
                                      ).ToList();
                var data20 = data10.GroupBy(c => c.Name).ToList();
                var data21 = new List<double?>();

                foreach (var itm in data20)
                {
                    int count = 0;
                    int fcount = 0;

                    foreach (var itm1 in itm)
                    {
                        count += itm1.Count;
                        if (itm1.finding == 1)
                        {
                            fcount += itm1.Count;
                        }
                    }
                    data21.Add((fcount * 100) / count);
                }

                chart.Type = Enums.ChartType.Pie;

                Data data = new Data();
                data.Labels = data1;
                var list = data21;
                PieDataset dataset = new PieDataset()
                {
                    Label = "My dataset",
                    BackgroundColor = new List<ChartColor>() {
                    ChartColor.FromHexString("#FF6384"),
                    ChartColor.FromHexString("#3366CC"),
                    ChartColor.FromHexString("#DC3912"),
                    ChartColor.FromHexString("#FF9900"),
                    ChartColor.FromHexString("#109618"),
                    ChartColor.FromHexString("#990099"),
                    ChartColor.FromHexString("#3B3EAC")
                },
                    HoverBackgroundColor = new List<ChartColor>() {
                    ChartColor.FromHexString("#FF6384"),
                    ChartColor.FromHexString("#3366CC"),
                    ChartColor.FromHexString("#DC3912"),
                    ChartColor.FromHexString("#FF9900"),
                    ChartColor.FromHexString("#109618"),
                    ChartColor.FromHexString("#990099"),
                    ChartColor.FromHexString("#3B3EAC")
                },
                    Data = (List<double?>)list
                };

                data.Datasets = new List<Dataset>();
                data.Datasets.Add(dataset);

                chart.Data = data;
            }
            else
            {
                var OP = (from op in await _organizationProcessRepository.GetAllListAsync()
                          join clqp in await _checklistQuestionOrganizationProcessRepository.GetAllListAsync() on op.Id equals clqp.OrganizationProcessId 
                          join aq in await _auditQuestionRepository.GetAllListAsync() on clqp.ChecklistQuestionId equals aq.QuestionId 
                          //join ql in await _checklistQuestionRepository.GetAllListAsync() on clqp.ChecklistQuestionId equals ql.Id into ps4
                          //from ql in ps4.DefaultIfEmpty()
                          join sl in await _checklistSubClauseRepository.GetAllListAsync() on aq.ChecklistSubClauseId equals sl.Id 
                          join cm in await _checklistMasterRepository.GetAllListAsync() on sl.ChecklistMasterId equals cm.Id
                          join cl in await _internalAuditPlanChecklistRepository.GetAllListAsync() on cm.ChecklistDetailId equals cl.ChecklistId 
                          where cl.InternalAuditPlanId == auditPlanId //&& aq.OrganizationProessId != null
                          group new { cm, sl, clqp, op,aq } by new { planchecklistId = cl.Id, checklistid = cm.ChecklistDetailId, checkquesId = aq.QuestionId, organizationP = op.OrganizationProcessName, organizationPId=aq.OrganizationProessId, organiId = op.Id, checklistsubId = sl.Id, question = aq.Description, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause, Finding = aq == null ? null : aq.FindingId } into grp
                          orderby grp.Key.organiId

                          select new
                          {
                              Count = grp.Count(),
                              Name = grp.Key.checklistclause,
                              Id = grp.Key.checllistid,
                              planchecklistId = grp.Key.planchecklistId,
                              checkquesId = grp.Key.checkquesId,
                              Opid = grp.Key.organizationPId,
                              OrganizationProcess = grp.Key.organizationP,
                              Question = grp.Key.question,
                              SubName = grp.Key.checklistsub,
                              SubId = grp.Key.checklistsubId,
                              finding = grp.Key.Finding

                          }
                                ).ToList();

             
                var data1 = OP.GroupBy(c => new {c.SubName, c.OrganizationProcess, c.Opid, c.planchecklistId,c.checkquesId }).ToList();

                List<OrganizationP> Ar = new List<OrganizationP>();

                List<string> Labeldata = new List<string>();

                //foreach (var itm in data1)
                //{

                //    OrganizationP Ars = new OrganizationP();
                //    List<Clauses> S = new List<Clauses>();
                //    Labeldata.Add(itm.Key.OrganizationProcess);
                //    Ars.ProcssName = itm.Key.OrganizationProcess;
                //    Ars.ProcessId = itm.Key.Opid;
                //    Ars.PlanchecklistId = itm.Key.planchecklistId;
                //    var data11 = itm.GroupBy(c => new { c.SubName, c.SubId });

                //    foreach (var itm1 in data11)
                //    {
                //        Clauses S1 = new Clauses();
                //        List<Ques> Q3 = new List<Ques>();


                //        S1.ClauseName = itm1.Key.SubName;
                //        S1.ClauseId = itm1.Key.SubId;
                //        S.Add(S1);
                //        foreach (var itm2 in itm1)
                //        {
                //            Ques Q2 = new Ques();
                //            Q2.QId = itm2.checkquesId.Value;
                //            Q2.Question = itm2.Question;
                //            Q3.Add(Q2);
                //        }

                //        S1.Questions = new List<Ques>();

                //        S1.Questions.AddRange(Q3);

                //    }
                //    Ars.SubClause = new List<Clauses>();
                //    Ars.SubClause.AddRange(S);
                //    Ar.Add(Ars);
                //}
               var data20 = OP.GroupBy(c => c.OrganizationProcess).ToList();

                var data21 = new List<double?>();

                foreach (var itm in data20)
                {
                    int count = 0;
                    int fcount = 0;
                    Labeldata.Add(itm.Key);
                    foreach (var itm1 in itm)
                    {
                        if (itm1.Opid != null)
                        {
                            count += itm1.Count;
                            if (itm1.finding == 1)
                            {
                                fcount += itm1.Count;
                            }
                        }
                    }
                    if (count == 0)
                    {
                        data21.Add(count);
                    }
                    else
                    {
                        data21.Add((fcount * 100) / count);
                    }
                }

                chart.Type = Enums.ChartType.Pie;

                Data data = new Data();
                data.Labels = Labeldata;
                var list = data21;
                PieDataset dataset = new PieDataset()
                {
                    Label = "My dataset",
                    BackgroundColor = new List<ChartColor>() {
                    ChartColor.FromHexString("#FF6384"),
                    ChartColor.FromHexString("#3366CC"),
                    ChartColor.FromHexString("#DC3912"),
                    ChartColor.FromHexString("#FF9900"),
                    ChartColor.FromHexString("#109618"),
                    ChartColor.FromHexString("#990099"),
                    ChartColor.FromHexString("#3B3EAC")
                },
                    HoverBackgroundColor = new List<ChartColor>() {
                    ChartColor.FromHexString("#FF6384"),
                    ChartColor.FromHexString("#3366CC"),
                    ChartColor.FromHexString("#DC3912"),
                    ChartColor.FromHexString("#FF9900"),
                    ChartColor.FromHexString("#109618"),
                    ChartColor.FromHexString("#990099"),
                    ChartColor.FromHexString("#3B3EAC")
                },
                    Data = (List<double?>)list
                };

                data.Datasets = new List<Dataset>();
                data.Datasets.Add(dataset);

                chart.Data = data;
            }
            ViewData["PieChart1"] = chart;
            ViewBag.Type = Type;

            return View();
        }
    }
}
