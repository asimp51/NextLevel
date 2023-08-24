using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using ChartJSCore.Models;
using GRC.InternalAudit;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.BySubClause
{
    public class BySubClauseViewComponent : GRCViewComponent
    {
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<ChecklistMaster> _checklistMasterRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;

        public BySubClauseViewComponent(IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ChecklistMaster> checklistMasterRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository)
        {
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _checklistMasterRepository = checklistMasterRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId,int ClauseId, int Type)
        {
            List<string> data1 = new List<string>();
            ViewBag.PlanId = auditPlanId;
            Chart chart = new Chart();

            if (Type == 1)
            {
                IEnumerable<dynamic> data10;
                //this is for dropdown
                var select = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                              join cm in await _checklistMasterRepository.GetAllListAsync() on acl.ChecklistId equals cm.ChecklistDetailId
                              where acl.InternalAuditPlanId == auditPlanId
                              select cm);

                ViewData["SubClause"] = select.Select(x => new SelectListItem()
                {
                    Text = x.MainClauseTitle,
                    Value = x.Id.ToString()
                }).ToList();


                if (ClauseId == 0)
                {
                    ViewBag.IsClause = true;

                    var data12 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                                  join cm in await _checklistMasterRepository.GetAllListAsync() on acl.ChecklistId equals cm.ChecklistDetailId
                                  where acl.InternalAuditPlanId == auditPlanId
                                  select cm.Id).FirstOrDefault();
                    //data1 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                    //         join aq in await _checklistMasterRepository.GetAllListAsync() on acl.ChecklistId equals aq.ChecklistDetailId
                    //         join sl in await _checklistSubClauseRepository.GetAllListAsync() on aq.Id equals sl.ChecklistMasterId
                    //         where sl.ChecklistMasterId == data12
                    //         select sl.SubClause).ToList();

                    data10 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                              join cm in await _checklistMasterRepository.GetAllListAsync() on acl.ChecklistId equals cm.ChecklistDetailId into ps1
                              from cm in ps1.DefaultIfEmpty()
                              join sl in await _checklistSubClauseRepository.GetAllListAsync() on cm.Id equals sl.ChecklistMasterId into ps2
                              from sl in ps2.DefaultIfEmpty()
                              join aq in await _auditQuestionRepository.GetAllListAsync() on sl.Id equals aq.ChecklistSubClauseId into ps3
                              from aq in ps3.DefaultIfEmpty()
                              where sl.ChecklistMasterId == data12
                              group new { cm, sl, aq } by new { checklistsubId = sl.Id, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause, Finding = aq == null ? null : aq.FindingId } into grp
                              orderby grp.Key.checklistsubId
                              select new
                              {
                                  Count = grp.Count(),
                                  Name = grp.Key.checklistclause,
                                  Id = grp.Key.checllistid,
                                  finding = grp.Key.Finding,
                                  SubName = grp.Key.checklistsub,
                                  SubId = grp.Key.checklistsubId
                              }
                                   ).ToList();
                }
                else
                {
                    ViewBag.IsClause = true;

                    //data1 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                    //        join aq in await _checklistMasterRepository.GetAllListAsync() on acl.ChecklistId equals aq.ChecklistDetailId
                    //        join sl in await _checklistSubClauseRepository.GetAllListAsync() on aq.Id equals sl.ChecklistMasterId
                    //        where acl.InternalAuditPlanId == auditPlanId && sl.ChecklistMasterId== ClauseId
                    //        select sl.SubClause).ToList();
                    data10 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                              join cm in await _checklistMasterRepository.GetAllListAsync() on acl.ChecklistId equals cm.ChecklistDetailId into ps1
                              from cm in ps1.DefaultIfEmpty()
                              join sl in await _checklistSubClauseRepository.GetAllListAsync() on cm.Id equals sl.ChecklistMasterId into ps2
                              from sl in ps2.DefaultIfEmpty()
                              join aq in await _auditQuestionRepository.GetAllListAsync() on sl.Id equals aq.ChecklistSubClauseId into ps3
                              from aq in ps3.DefaultIfEmpty()
                              where acl.InternalAuditPlanId == auditPlanId && sl.ChecklistMasterId == ClauseId
                              group new { cm, sl, aq } by new { checklistsubId = sl.Id, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause, Finding = aq == null ? null : aq.FindingId } into grp
                              orderby grp.Key.checklistsubId
                              select new
                              {
                                  Count = grp.Count(),
                                  Name = grp.Key.checklistclause,
                                  Id = grp.Key.checllistid,
                                  finding = grp.Key.Finding,
                                  SubName = grp.Key.checklistsub,
                                  SubId = grp.Key.checklistsubId
                              }
                                    ).ToList();
                }
                var data20 = data10.GroupBy(c => c.SubName).ToList();
                var data21 = new List<double?>();
                var data22 = new List<double?>();

                foreach (var itm in data20)
                {
                    int count = 0;
                    int fcount = 0;
                    data1.Add(itm.Key);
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

                foreach (var itm in data20)
                {
                    int count = 0;
                    int fcount = 0;
                    foreach (var itm1 in itm)
                    {
                        count += itm1.Count;
                        if (itm1.finding == 2)
                        {
                            fcount += itm1.Count;
                        }
                    }
                    data22.Add((fcount * 100) / count);
                }

                chart.Type = Enums.ChartType.Radar;

                Data data = new Data();
                data.Labels = data1;
                var list = data21;
                var list2 = data22;

                RadarDataset dataset1 = new RadarDataset()
                {
                    Label = "Compliant",
                    BackgroundColor = new List<ChartColor>() { ChartColor.FromRgba(29, 209, 161, 0.2) },
                    BorderColor = new List<ChartColor>() { ChartColor.FromRgba(179, 181, 198, 1) },
                    PointBackgroundColor = new List<ChartColor>() { ChartColor.FromRgba(179, 181, 198, 1) },
                    PointBorderColor = new List<ChartColor>() { ChartColor.FromHexString("#fff") },
                    PointHoverBackgroundColor = new List<ChartColor>() { ChartColor.FromHexString("#fff") },
                    PointHoverBorderColor = new List<ChartColor>() { ChartColor.FromRgba(179, 181, 198, 1) },
                    Data = (List<double?>)list
                };

                RadarDataset dataset2 = new RadarDataset()
                {
                    Label = "Non Compliant",
                    BackgroundColor = new List<ChartColor>() { ChartColor.FromRgba(211, 105, 105, 0.2) },
                    BorderColor = new List<ChartColor>() { ChartColor.FromRgba(255, 99, 132, 1) },
                    PointBackgroundColor = new List<ChartColor>() { ChartColor.FromRgba(255, 99, 132, 1) },
                    PointBorderColor = new List<ChartColor>() { ChartColor.FromHexString("#fff") },
                    PointHoverBackgroundColor = new List<ChartColor>() { ChartColor.FromHexString("#fff") },
                    PointHoverBorderColor = new List<ChartColor>() { ChartColor.FromRgba(255, 99, 132, 1) },
                    Data = (List<double?>)list2
                };
                //var color = new List<ChartColor>();
                //foreach (var itm in data1)
                //{
                //    var scolor = ChartColor.FromHexString(String.Format("#{0:X6}", new Random().Next(0x1000000)));

                //     color.Add(scolor);
                //}
                //PieDataset dataset = new PieDataset()
                //{
                //    Label = "My dataset",
                //    BackgroundColor = color,
                //    HoverBackgroundColor = color,
                //    Data = (List<double?>)list
                //};
                data.Datasets = new List<Dataset>();
                data.Datasets.Add(dataset1);
                data.Datasets.Add(dataset2);

                chart.Data = data;
                //data.Datasets = new List<Dataset>();
                //data.Datasets.Add(dataset);

                //chart.Data = data;
            }
            else
            {
                ViewBag.IsClause = false;

            }
            ViewData["PieChart3"] = chart;
            return View();
        }
    }
    public static class impFunctions
    {
        public static ExpandoObject ToExpando(this object anonymousObject)
        {
            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(anonymousObject);
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (var item in anonymousDictionary)
                expando.Add(item);
            return (ExpandoObject)expando;
            //< string, decimal?, decimal?, System.DateTime, decimal?, decimal?, int?, string>
        }
    }

}
