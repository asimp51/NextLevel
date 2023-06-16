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
using Newtonsoft.Json;
using System.Data;
using GRC.Analytics;
using NPOI.HPSF;
using Spire.Presentation;
using System.Web.Mvc;
using HtmlHelper = Microsoft.AspNetCore.Mvc.ViewFeatures.HtmlHelper;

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
            ViewBag.DepartmentData = null;
            ViewBag.Classification = null;
            ViewBag.AuditData = null;

           Chart chart = new Chart();
            Data datalist = new Data();
            Chart chart1 = new Chart();
            Data datalist1 = new Data();
            Chart chart2 = new Chart();
            Data datalist2 = new Data();
            Random r = new Random();
            List<string> dpt = new List<string>();
            string[] Type = { "Internal Audit", "Operational Audit", "Financial Audit", "Supply Chain Audit", "Customer Audit", "External Audit" };
            int[] Typeid = { 1, 2, 3, 4, 5, 6 };
            int[] Classificationid = { 1, 2 };
            var labels = new List<KeyValuePair<long, string>>();
            ViewBag.Favorite = IsFavorite;
            IEnumerable<dynamic> DepartmentData = await _internalAuditSchedulesAppService.AuditByDepartmentChart();
            if (DepartmentData.Count() != 0)
               {
                var series = new List<Serie>();

                foreach (var itm in DepartmentData)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "Department")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ApexDataYTD(DepartmentData, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.DepartmentData = JsonConvert.SerializeObject(series);
                ViewBag.DepartmentField = JsonConvert.SerializeObject(DepartmentData.Select(c => c.Department).ToArray());
                

            }



            IEnumerable<dynamic> Classification = await _internalAuditSchedulesAppService.ByAuditFindingClassification();
            
            if (Classification.Count() != 0)
            {
                ViewBag.Major = Classification.Where(c => c.classification == 1).Sum(c => c.classificationCount);
               ViewBag.Minor = Classification.Where(c => c.classification == 2).Sum(c => c.classificationCount);
               ViewBag.Classification = JsonConvert.SerializeObject(Classification);

            }
          
            IEnumerable<dynamic> AuditCountByStatus = await _internalAuditSchedulesAppService.AuditCountByStatus();

          
            if (AuditCountByStatus.Count() != 0)
            {
                ViewBag.Active = AuditCountByStatus.Where(c => c.Status != 6).Sum(c=>c.auditCount);
                ViewBag.Completed = AuditCountByStatus.Where(c => c.Status == 6).Sum(c => c.auditCount);
  
            }
            IEnumerable<dynamic> AuditCount = await _internalAuditSchedulesAppService.AuditCount();

            if (AuditCount.Count() != 0)
            {
                
                ViewBag.Supplier = AuditCount.Where(c => c.type == 4).Sum(c => c.auditCount);
                ViewBag.Customer = AuditCount.Where(c => c.type == 5 || c.type == 6).Sum(c => c.auditCount);
                ViewBag.Internal = AuditCount.Where(c => c.type == 1).Sum(c => c.auditCount);
                ViewBag.Operational = AuditCount.Where(c => c.type == 2).Sum(c => c.auditCount);
                ViewBag.Financial = AuditCount.Where(c => c.type == 3).Sum(c => c.auditCount);
                ViewBag.External = AuditCount.Where(c => c.type == 6).Sum(c => c.auditCount);

            }
            IEnumerable<dynamic> AuditData = await _internalAuditSchedulesAppService.AuditChartYTD();

            if (AuditData.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in AuditData)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "a" && ser.Key!="Period")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ApexDataYTD(AuditData, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();
                           
                            series.Add(serie);

                        }
                    }
                    break;
                }
                 ViewBag.AuditData = JsonConvert.SerializeObject(series);
                ViewBag.CategoryData = JsonConvert.SerializeObject(AuditData.Select(c => c.Period).ToArray());
              //  ViewBag.AuditField = ConvertYTD(AuditData);


            }
            IEnumerable<dynamic> ClassificationData = await _internalAuditSchedulesAppService.ByAuditFindingClassificationChart();

            if (ClassificationData.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in ClassificationData)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "departmentName")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ApexDataYTD(ClassificationData, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.ClassificationData = JsonConvert.SerializeObject(series);
                ViewBag.ClassificationCategory = JsonConvert.SerializeObject(ClassificationData.Select(c => c.departmentName).ToArray());
			}
           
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
        public static object[] ApexDataYTD(dynamic chartdata,string Key)
        {

            object[] array = new object[chartdata.Count];
            int k = 0;
            foreach (var item in chartdata)
            {
                foreach (var itm in item)
                {
                    if (itm.Key==Key)
                    {
                        array[k] = itm.Value;
                        k++;
                    }

                }
            }

            return array;
        }


        public static object[] ApexData(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];
            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Key;

                    k++;

                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Value;

                    k++;

                }
                array[j] = (array1);
                j++;

            }



            return array;
        }
        public class Serie
		{
			[JsonProperty("name")]
			public string Name { get; set; }

			[JsonProperty("data")]
			public IList<object> Data { get; set; }
		}
		public static object[] ChartDataYTD(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count+1];

            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count-1];
                int k = -1;

                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Key;
                    }
                    // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                    k++;
                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count-1];

                int k = -1;
                foreach(var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Value;
                    }
                   
                    k++;

                }
                array[j] = (array1);
                j++;
            }



            return array;
        }


        public static object[] ChartData(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count+1];
            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {
                    
                        array1[k] = item.Key ;
                   
                    k++;

                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {
                   
                        array1[k] = item.Value;
                    
                    k++;

                }
                array[j] =(array1);
                j++;

            }



            return array;
        }

        public static object[] ConvertYTD(dynamic data)
        {

            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
            object[] array = new object[anonymousDictionary.Count - 1];
            int k = -1;

            foreach (var item in anonymousDictionary)
            {
                if (k != -1)
                {
                    array[k] = item.Key;
                }
                // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                k++;
            }
            return array;
        }

        public static object[] Convert(dynamic data)
        {

            IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
            object[] array = new object[anonymousDictionary.Count];
            int k = 0;

            foreach (var item in anonymousDictionary)
            {
                    array[k] = item.Key;

                k++;
            }
            return array;
        }

    }
}


