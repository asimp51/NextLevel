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

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditReport
{
    public class AuditReportViewComponent : GRCViewComponent
    {
        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
        public AuditReportViewComponent(IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ChecklistMaster> checklistMastersRepository)
        {
          
            _checklistMastersRepository = checklistMastersRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistDetailRepository = checklistDetailRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
             _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId)
        {


            //(from aq in await _auditQuestionRepository.GetAllListAsync()
            //         join cls in await _checklistSubClauseRepository.GetAllListAsync() on aq.ChecklistSubClauseId equals cls.Id
            //         join clq in await _checklistQuestionRepository.GetAllListAsync() on aq.QuestionId equals clq.Id
            //         where aq.InternalAuditPlanChecklistId == iacl
            //         select new
            //         {
            //             AuditQuestion = aq,
            //             ChecklistSub = cls,
            //             ChecklistQuestion = clq,


            //         }).ToList();
            //(from cld in await _checklistDetailRepository.GetAllListAsync()
            //             join clm in await _checklistMastersRepository.GetAllListAsync() on cld.Id equals clm.ChecklistDetailId
            //             join cls in await _checklistSubClauseRepository.GetAllListAsync() on clm.Id equals cls.ChecklistMasterId
            //             join clq in await _checklistQuestionRepository.GetAllListAsync() on cls.Id equals clq.ChecklistSubClauseId
            //             where cld.Id == iacl

            //             select new
            //             {
            //                 ChecklistMasters= clm,
            //                 ChecklistSubClauses= cls,
            //                 ChecklistQuestions= clq
            //             }).GroupBy(c=>c.ChecklistMasters).ToList();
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
                         group new { cm, sl, aq } by new { checklistsubId = sl.Id, question= ql.Question, checllistid = cm.Id, checklistclause = cm.MainClauseTitle, checklistsub = sl.SubClause, Finding = aq == null ? null : aq.FindingId } into grp
                         orderby grp.Key.checklistsubId
                         select new
                         {
                             Count = grp.Count(),
                             Name = grp.Key.checklistclause,
                             Id = grp.Key.checllistid,
                             Question= grp.Key.question,
                             finding = grp.Key.Finding,
                             SubName = grp.Key.checklistsub,
                             SubId = grp.Key.checklistsubId
                         }
                                ).ToList();
        
        var data20 = data2.GroupBy(c => new { c.SubName }).ToList();
            List<AuditReport> Ar = new List<AuditReport>();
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
                    Q1.Compliant = itm1.finding==null ? 0 : itm1.finding;
                   count += itm1.Count;
                    
                    if (itm1.finding!=null && itm1.finding == 1)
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
                Ars.CPercentage= (f1count * 100) / count;
                Ars.NPercentage = (f2count * 100) / count;
                Ar.Add(Ars);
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
        }
        public class AuditReport
        {
            public List<Percentage> Question { get; set; }
            public string SubCaluse { get; set; }
            public int CPercentage { get; set; }
            public int NPercentage { get; set; }



        }
    }
  
}
