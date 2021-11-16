using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using ChartJSCore.Models;

using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.ByAudit
{
    public class ByAuditViewComponent : GRCViewComponent
    {

        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        public ByAuditViewComponent(IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository)
        {
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _auditQuestionRepository = auditQuestionRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId,bool IsList,int Type)
        {
            ViewBag.IsList = IsList;
            var data1 = (from acl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                         join aq in await _auditQuestionRepository.GetAllListAsync() on acl.Id equals aq.InternalAuditPlanChecklistId
                         where acl.InternalAuditPlanId == auditPlanId
                         group aq by aq.FindingId into bGroup
                         orderby bGroup.Key
                         select new
                         {
                             Count = bGroup.Count(),
                             Finding = bGroup.Key
                         }
                                  ).ToList();
            if (data1.Count != 0)
            {
                var total = data1.Where(c => c.Finding == 1 || c.Finding == 2).Select(c => c.Count);
                var f1count = Math.Round(((double)data1[0].Count * 100) / total.Sum());
                var f2count = Math.Round(((double)data1[1].Count * 100) / total.Sum());
                ViewBag.C = f1count;
                ViewBag.N = f2count;

                Chart chart = new Chart();
                chart.Type = Enums.ChartType.Pie;
                var listper = new List<Percentage>()
            {
           new Percentage() {Percent= f1count.ToString()+" %" },
          new Percentage() {Percent= f2count.ToString()+" %" },


            };

                Data data = new Data();
                data.Labels = new List<string>() { "Compliant", "Non-Compliant" };
                var list = new List<double?>() { f1count, f2count };
                PieDataset dataset = new PieDataset()
                {
                    Label = "My dataset",
                    BackgroundColor = new List<ChartColor>() {
                    ChartColor.FromHexString("#8fce00"),
                    ChartColor.FromHexString("#cc0000"),
                },
                    HoverBackgroundColor = new List<ChartColor>() {
                    ChartColor.FromHexString("#8fce00"),
                    ChartColor.FromHexString("#cc0000"),
                },
                    Data = (List<double?>)list,

                };

                data.Datasets = new List<Dataset>();
                data.Datasets.Add(dataset);
                data.PluginDynamic = new Dictionary<string, object>() { { "plugins", listper } };

                chart.Data = data;
                ViewData["PieChart"] = chart;
            }
            else {
                ViewData["PieChart"] = null;
                ViewBag.C = 0;
                ViewBag.N = 0;
            }

            return View();
        }
        public class Percentage 
        {
            public string Percent { get; set; }

        }
    }
  
}
