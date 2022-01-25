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
using Abp.Authorization.Users;
using GRC.Authorization.Roles;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats
{
    public class AuditStatsViewComponent : GRCViewComponent
    {
        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;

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
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;

        public AuditStatsViewComponent(IInternalAuditSchedulesAppService internalAuditSchedulesAppService,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository,IRepository<AuditFinding> auditFindingRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository)
        {
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;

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
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _sessionCache = sessionCache;
            _auditFindingRepository = auditFindingRepository;

        }
        public async Task<IViewComponentResult> InvokeAsync(DateTime? startDate, DateTime? endDate, List<int?> sites, List<int?> categories, bool IsFavorite = false)
        {
            ViewBag.Major = 0;
            ViewBag.Minor = 0;
            ViewBag.Active = 0;
            ViewBag.Completed = 0;
            ViewBag.Supplier = 0;
            ViewBag.Customer = 0;
            ViewBag.Internal = 0;
            ViewBag.Operational = 0;
            ViewBag.Financial = 0;
            ViewBag.External = 0;
            ViewBag.Favorite = false;
           Chart chart = new Chart();
            Data datalist = new Data();
            Chart chart1 = new Chart();
            Data datalist1 = new Data();
            Chart chart2 = new Chart();
            Data datalist2 = new Data();
            Random r = new Random();
            List<string> dpt =new List<string>();
            string[] Type = { "Internal Audit", "Operational Audit", "Financial Audit", "Supply Chain Audit", "Customer Audit", "External Audit" };
            int[] Typeid = { 1,2,3,4,5,6};
            int[] Classificationid = { 1, 2};
            var labels = new List<KeyValuePair<long, string>>();
               ViewBag.Favorite = IsFavorite;

                   var DepartmentData = await _internalAuditSchedulesAppService.AuditByDepartmentChart();
            //(from acl in await _internalAuditScheduleRepository.GetAllListAsync()
            //                      join ind in await _internalAuditScheduleDepartmentsRepository.GetAllListAsync() on acl.Id equals ind.InternalAuditScheduleId into ps4
            //                      from ind in ps4.DefaultIfEmpty()
            //                      join ou in await _organizationUnitRepository.GetAllListAsync() on ind == null ? 0 : ind.OrganizationUnitId equals ou.Id into ps5
            //                      from ou in ps5.DefaultIfEmpty()
            //                      group new { acl, ou } by new { acl.AuditTypeId, Depatments = ou == null ? null : ou } into bGroup
            //                      // where acl.CreationTime <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
            //                      //    orderby bGroup.Key
            //                      select new
            //                      {
            //                          Count = bGroup.Count(),
            //                          Type = bGroup.Key.AuditTypeId,
            //                          Department = bGroup.Key.Depatments
            //                      }).ToList();
            //DepartmentData = DepartmentData.Where(c => c.Department != null).ToList();
            //if (DepartmentData.Count != 0)
            //{
            //    chart1.Type = Enums.ChartType.Bar;
            //    dpt = DepartmentData.GroupBy(c => c.Department.DisplayName).Select(c => c.Key).ToList();
            //    var dptid = DepartmentData.GroupBy(c => c.Department).ToList();
            //    foreach (var itm in dptid)
            //    {
            //        labels.Add(new KeyValuePair<long, string>(itm.Key.Id, itm.Key.DisplayName));

            //    }

            //    datalist1.Labels = new List<string>(dpt);
            //    datalist1.Datasets = new List<Dataset>();
            //    foreach (var itm in Typeid)
            //    {
            //        var data = new List<double?>();

            //        foreach (var itmr in labels)
            //        {
            //            var month = DepartmentData.Where(c => c.Department.Id == itmr.Key && c.Type == itm).FirstOrDefault();
            //            if (month != null)
            //            {
            //                var totalData = DepartmentData.Where(c => c.Department.Id == itmr.Key && c.Type == itm).FirstOrDefault().Count;
            //                data.Add(totalData);
            //            }
            //            else
            //            {
            //                data.Add(0);
            //            }


            //        }

            //        BarDataset dataset = new BarDataset()
            //        {

            //            Label = itm == 1 ? "Internal Audit" : itm == 2 ? "Operational Audit" : itm == 3 ? "Financial Audit" : itm == 4 ? "Supply Chain Audit" : itm == 5 ? "Customer Audit" : "External Audit",
            //            Data = new List<double?>(data.ToArray()),
            //            BackgroundColor = new List<ChartColor>
            //{
            //    ChartColor.FromRgba(Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), 0.2),

            //},
            //            BorderColor = new List<ChartColor>
            //{
            //    ChartColor.FromRgb(Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256))),

            //},
            //            BorderWidth = new List<int>() { 1 }
            //        };
            //        datalist1.Datasets.Add(dataset);

            //    }


            //}


            var Classification = await _internalAuditSchedulesAppService.ByAuditFindingClassification();
                //(from acl in await _auditFindingRepository.GetAllListAsync()
                //                      where acl.CreationTime <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
                //                      group new { acl } by new { Classification = acl.Classification, Finding = acl } into bGroup
                //                      select new
                //                      {
                //                          Count = bGroup.Count(),
                //                          Classifi = bGroup.Key.Classification,
                //                          Finding = bGroup.Key.Finding
                //                      }).ToList();
                //if (Classification.Count != 0)
                //{
                   ViewBag.Major = Classification.Where(c => c.classification == 1).Sum(c => c.classificationCount);
                   ViewBag.Minor = Classification.Where(c => c.classification == 2).Sum(c => c.classificationCount);
                //    datalist2.Labels = new List<string>(dpt);
                //    datalist2.Datasets = new List<Dataset>();
                //    foreach (var itm in Classificationid)
                //    {
                //        var data = new List<double?>();

            //        foreach (var itmr in labels)
            //        {
            //            var month = Classification.Where(c => c.Finding.OrganizationUnitId == itmr.Key && c.Classifi == itm).FirstOrDefault();
            //            if (month != null)
            //            {
            //                var totalData = Classification.Where(c => c.Finding.OrganizationUnitId == itmr.Key && c.Classifi == itm).Count();
            //                data.Add(totalData);
            //            }
            //            else
            //            {
            //                data.Add(0);
            //            }


            //        }

            //        BarDataset dataset = new BarDataset()
            //        {

            //            Label = itm == 1 ? "Major NCs" : "Minor NCs",
            //            Data = new List<double?>(data.ToArray()),
            //            BackgroundColor = new List<ChartColor>
            //{
            //    ChartColor.FromRgba(Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), 0.2),

            //},
            //            BorderColor = new List<ChartColor>
            //{
            //    ChartColor.FromRgb(Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256))),

            //},
            //            BorderWidth = new List<int>() { 1 }
            //        };
            //        datalist2.Datasets.Add(dataset);

            //    }
            //}
            //var aDdata = AuditData.GroupBy(c => c.Department).Where(c=>c.Key!="").Select(c=>c.Key).Distinct().ToList();
            var AuditData = await _internalAuditSchedulesAppService.AuditChartYTD();
            //(from acl in await _internalAuditScheduleRepository.GetAllListAsync()
            //                     // where acl.CreationTime <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
            //                 group acl by new { acl.Status, acl.AuditTypeId, acl.Date.Month } into bGroup
            //                 //    orderby bGroup.Key
            //                 select new
            //                 {
            //                     Count = bGroup.Count(),
            //                     Status = bGroup.Key.Status,
            //                     Type = bGroup.Key.AuditTypeId,
            //                     Month = bGroup.Key.Month
            //                 }).ToList();
            //if (AuditData.Count != 0)
            //{
            //    ViewBag.Active = AuditData.Where(c => c.Status != 6).Sum(c => c.Count);
            //    ViewBag.Completed = AuditData.Where(c => c.Status == 6).Sum(c => c.Count);
            //ViewBag.Supplier = AuditData.Where(c => c.Type == 4).Sum(c => c.Count);
            //ViewBag.Customer = AuditData.Where(c => c.Type == 5 || c.Type == 6).Sum(c => c.Count);
            //ViewBag.Internal = AuditData.Where(c => c.Type == 1).Sum(c => c.Count);
            //ViewBag.Operational = AuditData.Where(c => c.Type == 2).Sum(c => c.Count);
            //ViewBag.Financial = AuditData.Where(c => c.Type == 3).Sum(c => c.Count);
            //ViewBag.External = AuditData.Where(c => c.Type == 6).Sum(c => c.Count);

            //chart.Type = Enums.ChartType.Bar;

            //    var labelsm = new List<KeyValuePair<int, string>> {
            //    new KeyValuePair<int,string>(1,"January"),
            //    new KeyValuePair<int,string>(2,"February"),
            //    new KeyValuePair<int,string>(3,"March"),
            //    new KeyValuePair<int,string>(4,"April"),
            //    new KeyValuePair<int,string>(5,"May"),
            //    new KeyValuePair<int,string>(6,"June"),
            //    new KeyValuePair<int,string>(7,"July"),
            //    new KeyValuePair<int,string>(8,"August"),
            //    new KeyValuePair<int,string>(9,"September"),
            //    new KeyValuePair<int,string>(10,"October"),
            //    new KeyValuePair<int,string>(11,"November"),
            //    new KeyValuePair<int,string>(12,"December")
            //};
            //    datalist.Labels = new List<string>() { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };


            //    datalist.Datasets = new List<Dataset>();



            //    int j = 1;
            //    foreach (var itmt in Type)
            //    {
            //        var data = new List<double?>();

            //        foreach (var itm in labelsm)
            //        {


            //            var month = AuditData.Where(x => x.Month == itm.Key && x.Type == j).FirstOrDefault();
            //            if (month != null)
            //            {
            //                var totalData = AuditData.Where(x => x.Month == itm.Key && x.Type == j).FirstOrDefault().Count;
            //                data.Add(totalData);
            //            }
            //            else
            //            {
            //                data.Add(0);
            //            }

            //        }

            //        BarDataset dataset = new BarDataset()
            //        {
            //            Label = itmt,
            //            Data = new List<double?>(data.ToArray()),
            //            BackgroundColor = new List<ChartColor>
            //{
            //    ChartColor.FromRgba(Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), 0.2),

            //},
            //            BorderColor = new List<ChartColor>
            //{
            //    ChartColor.FromRgb(Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256)), Convert.ToByte(r.Next(0, 256))),

            //},
            //            BorderWidth = new List<int>() { 1 }
            //        };
            //        datalist.Datasets.Add(dataset);

            //        j++;
            //    }


            //}


            //chart.Data = datalist;
            //chart1.Data = datalist1;
            //chart2.Data = datalist2;


            //var options = new Options
            //{
            //    Scales = new Scales(),
            //};

            //var scales = new Scales
            //{
            //    YAxes = new List<Scale>
            //    {
            //        new CartesianScale
            //        {
            //            Ticks = new CartesianLinearTick
            //            {
            //                BeginAtZero = true
            //            }
            //        }
            //    },
            //    XAxes = new List<Scale>
            //    {
            //        new BarScale
            //        {
            //            BarPercentage = 0.5,
            //            BarThickness = 6,
            //            MaxBarThickness = 8,
            //            MinBarLength = 2,
            //            GridLines = new GridLine()
            //            {
            //                OffsetGridLines = true
            //            }
            //        }
            //    }
            //};

            //options.Scales = scales;

            //chart.Options = options;

            //chart.Options.Layout = new Layout
            //{
            //    Padding = new Padding
            //    {
            //        PaddingObject = new PaddingObject
            //        {
            //            Left = 10,
            //            Right = 12
            //        }
            //    }
            //};

           var Auditor = (from u in await _userRepository.GetAllListAsync()
                       join ur in await _userRoleRepository.GetAllListAsync() on u.Id equals ur.UserId
                       join rr in await _roleRepository.GetAllListAsync() on ur.RoleId equals rr.Id
                       where rr.Name == "Auditor"
                       select u).ToList();
            ViewBag.Auditor= Auditor;

            //ViewData["BarChart"] = chart;
            //ViewData["BarChart1"] = chart1;
            //ViewData["BarChart2"] = chart2;

            return await Task.FromResult((IViewComponentResult)View());
        }
       

    }
}


