using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Organizations;
using GRC.LookUps;
using Abp.Domain.Repositories;
using Abp.Organizations;
using System.Collections.Generic;
using GRC.LookUps.Dtos;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.Authorization.Users;
using Abp.Authorization.Users;
using GRC.Authorization.Roles;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using GRC.Web.Areas.App.Models.InternalAuditPlans;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;
using DevExpress.DashboardWeb;
using Microsoft.AspNetCore.Http;
using GRC.RiskManagement;
using System.IO;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Web.Areas.App.DataSources;
using GRC.BCM.Dtos;
using GRC.MRM;
using Microsoft.EntityFrameworkCore;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules)]
    public class InternalAuditSchedulesController : GRCControllerBase
    {
        //private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
        //private readonly IOrganizationUnitAppService  _organizationUnitAppService;
        //private readonly IInternalAuditScheduleDepartmentsesAppService _internalAuditScheduleDepartmentsesAppService;
        //private readonly ILTAuditCriteriasAppService _ltAuditCriteriasAppService;
        //private readonly ILTAuditTypesAppService _ltAuditTypesAppService;
        //private readonly IInternalAuditScheduleAuditCriteriasesAppService _internalAuditScheduleAuditCriteriasesAppService;


        //public InternalAuditSchedulesController(IInternalAuditScheduleAuditCriteriasesAppService internalAuditScheduleAuditCriteriasesAppService, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IOrganizationUnitAppService organizationUnitAppService, IInternalAuditScheduleDepartmentsesAppService internalAuditScheduleDepartmentsesAppService, ILTAuditTypesAppService ltAuditTypesAppService, ILTAuditCriteriasAppService ltAuditCriteriasAppService)
        //{
        //	_internalAuditSchedulesAppService = internalAuditSchedulesAppService;
        //	_organizationUnitAppService = organizationUnitAppService;
        //	_internalAuditScheduleDepartmentsesAppService = internalAuditScheduleDepartmentsesAppService;
        //	_ltAuditCriteriasAppService = ltAuditCriteriasAppService;
        //	_ltAuditTypesAppService = ltAuditTypesAppService;
        //	_internalAuditScheduleAuditCriteriasesAppService = internalAuditScheduleAuditCriteriasesAppService;

        //}
        private readonly IRisksAppService _risksAppService;
        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
		private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
		private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
		private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
		private readonly IRepository<LTAuditType, int> _lookup_ltAuditTypeRepository;
		private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
		private readonly IRepository<User, long> _userRepository;
		private readonly IRepository<UserRole, long> _userRoleRepository;
		private readonly IRepository<Role> _roleRepository;
        private readonly IManagementReviewsAppService _managementReviewsAppService;

        public InternalAuditSchedulesController(IRepository<Role> roleRepository,IRepository<UserRole, long> userRoleRepository,IRepository<User, long> userRepository,IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriaRepository, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<LTAuditType, int> lookup_ltAuditTypeRepository, IRisksAppService risksAppService, IManagementReviewsAppService managementReviewsAppService)
		{
			_internalAuditSchedulesAppService = internalAuditSchedulesAppService;
			_organizationUnitRepository = organizationUnitRepository;
			_internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentRepository;
			_ltAuditCriteriaRepository = ltAuditCriteriaRepository;
			_lookup_ltAuditTypeRepository = lookup_ltAuditTypeRepository;
			_internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriaRepository;
			_userRepository = userRepository;
			_userRoleRepository = userRoleRepository;
			_roleRepository = roleRepository;
            _risksAppService = risksAppService;
            _managementReviewsAppService = managementReviewsAppService;

        }
        public async Task<ActionResult> Index(GetAllInternalAuditSchedulesInput input)
        {


			var filteredInternalAuditSchedules = await _internalAuditSchedulesAppService.GetAll(input);
			ViewBag.Auditor = false;
			var AuditorRole = (from u in _userRepository.GetAllList()
                               join ur in _userRoleRepository.GetAllList() on u.Id equals ur.UserId
                               join r in _roleRepository.GetAllList() on ur.RoleId equals r.Id
                               where (r.Name == StaticRoleNames.Tenants.Auditor || r.Name== StaticRoleNames.Tenants.ManagementRepresentative) && u.Id == AbpSession.UserId
                               select u).FirstOrDefault();
            if (AuditorRole != null)
            {
				ViewBag.Auditor = true;


			}

            return View(filteredInternalAuditSchedules);
			
		}

		public ActionResult Setup()
		{

			var model = new InternalAuditSchedulesViewModel
			{
				FilterText = ""
			};

			return View(model);
		}

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Audit");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create, AppPermissions.Pages_InternalAuditSchedules_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
			GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput;

			if (id.HasValue){
				getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)id });
			
			}
				else {
				getInternalAuditScheduleForEditOutput = new GetInternalAuditScheduleForEditOutput
				{
					InternalAuditSchedule = new CreateOrEditInternalAuditScheduleDto()
				};
			

				getInternalAuditScheduleForEditOutput.InternalAuditSchedule.Date = DateTime.Now;
			}

			var viewModel = new CreateOrEditInternalAuditScheduleViewModel()
			{
				InternalAuditSchedule = getInternalAuditScheduleForEditOutput.InternalAuditSchedule,
				AuditType= getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId==0 ? 1 : getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId,
                //InternalAuditSchedulesOrganizationUnitWithDepartmentList = await _internalAuditSchedulesAppService.GetAllOrganizationUnitForTableDropdown(),
                //OrganizationUnits = getInternalAuditScheduleForEditOutput.InternalAuditSchedule.OrganizationUnits != null ? getInternalAuditScheduleForEditOutput.InternalAuditSchedule.OrganizationUnits.Split(',').Select(item => { long.TryParse(item, out long id); return id; }).ToArray() : null,
          
			};
            return View(viewModel);
        }
        [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create, AppPermissions.Pages_InternalAuditSchedules_Edit)]
		public async Task<PartialViewResult> CreateOrEditByAudit(int? id,int auditTypeId)
		{
			GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput;
			List<OrganizationUnit> OrganizationUnits = null;
			List<LTAuditCriteriaLTAuditTypeLookupTableDto> AuditCriterias = null;
			List<long> MemberedOrganizationUnits = null;
			List<int> MemberedAuditCriteria = null;
			if (id.HasValue)
			{
				getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)id });
				OrganizationUnits = _organizationUnitRepository.GetAllList();
				AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
								//  join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
								  where o.LTAuditTypeId== auditTypeId
								  select new LTAuditCriteriaLTAuditTypeLookupTableDto
								  {
									  Id = o.Id,
									  DisplayName = o.AuditCriteriaName

								  }).ToList();

				MemberedAuditCriteria = (from o in _internalAuditScheduleAuditCriteriasRepository.GetAll()
										 where o.InternalAuditScheduleId == id
										 select o.LTAuditCriteriaId).ToList();

				MemberedOrganizationUnits = (from o in _internalAuditScheduleDepartmentsRepository.GetAll()
											 where o.InternalAuditScheduleId == id
											 select o.OrganizationUnitId).ToList();
			}
			else
			{
				getInternalAuditScheduleForEditOutput = new GetInternalAuditScheduleForEditOutput
				{
					InternalAuditSchedule = new CreateOrEditInternalAuditScheduleDto()
				};
				OrganizationUnits = _organizationUnitRepository.GetAllList();
				AuditCriterias = (from o in _ltAuditCriteriaRepository.GetAll()
									  //  join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.LTAuditTypeId equals o1.Id
								  where o.LTAuditTypeId == auditTypeId
								  select new LTAuditCriteriaLTAuditTypeLookupTableDto
								  {
									  Id = o.Id,
									  DisplayName = o.AuditCriteriaName

								  }).ToList();

				getInternalAuditScheduleForEditOutput.InternalAuditSchedule.Date = DateTime.Now;
			}

			var viewModel = new CreateOrEditInternalAuditScheduleViewModel()
			{
				InternalAuditSchedule = getInternalAuditScheduleForEditOutput.InternalAuditSchedule,
				AllOrganizationUnits = OrganizationUnits,
				AuditCriteria = AuditCriterias,
				MemberedOrganizationUnits = MemberedOrganizationUnits,
				MemberedAuditCriteria = MemberedAuditCriteria,
				AuditType = getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId == 0 ? auditTypeId : getInternalAuditScheduleForEditOutput.InternalAuditSchedule.AuditTypeId,
                InternalAuditSchedulesOrganizationUnitWithDepartmentList = await _internalAuditSchedulesAppService.GetAllOrganizationUnitForTableDropdown(),
                OrganizationUnits = getInternalAuditScheduleForEditOutput.InternalAuditSchedule.OrganizationUnits != null ? getInternalAuditScheduleForEditOutput.InternalAuditSchedule.OrganizationUnits.Split(',').Select(item => { long.TryParse(item, out long id); return id; }).ToArray() : null,

            };

			return PartialView("_CreateOrEditByAudit", viewModel);
		}

		public async Task<ViewComponentResult> GetCompliance(int auditPlanId)
		{
			var data= ViewComponent("ByAudit", new { auditPlanId = auditPlanId, IsList = true });
			return data;
		}
		[HttpPost]
		public async Task<ViewComponentResult> GetSignature()
		{
			return ViewComponent("UserSignature");
		}
		[HttpPost]
		public async Task<ActionResult> GetReport(int? auditPlanid,int Ischart,int Type,bool IsReport=false)
		{
			ViewBag.Id = auditPlanid;
			ViewBag.Ischart = Ischart;
			ViewBag.Type = Type;
			ViewBag.IsReport = IsReport;
			var obj = new CreateOrEditInternalAuditPlanViewModel();
			return PartialView("_GetReport", obj);
		}


		
		[HttpPost]
		public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId)
		{

			return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = 5 });
		}


		[HttpPost]
		public async Task<ViewComponentResult> GetStatsVC()
		{

			return ViewComponent("AuditStats");
		}

		public async Task<ActionResult> ViewInternalAuditSchedule(int id)
        {
			var getInternalAuditScheduleForViewDto = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForView(id);

            var model = new InternalAuditScheduleViewModel()
            {
                InternalAuditSchedule = getInternalAuditScheduleForViewDto.InternalAuditSchedule
            };

            return View(model);
        }

		[HttpPost]
		public async Task<ViewComponentResult> GetNewChart(int? PlanId,int? id,int Type)
		{


			return ViewComponent("BySubClause", new { auditPlanId= PlanId, ClauseId= id,Type= Type });
		}

		[HttpPost]
		public async Task<ActionResult> AuditByDepartmentChart()
		{
			ViewBag.DepartmentData = null;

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

            return PartialView("_AuditByDepartmentChart", ViewBag.DepartmentData);
		}


        public async Task<ActionResult> Report(int id,int Type)
        {
            var output = await _internalAuditSchedulesAppService.GetAuditReport(id, Type);
            //  var reportdata = await _risksAppService.GetTestTReport();


            var report = new PredefinedReports.AuditReport();
            //using (var ms = new MemoryStream(reportdata.Report.ReportLayout))
            //{
            //    report.LoadLayoutFromXml(ms);
            //}
            // Set the parameter value  
            //    report.Parameters["ReportId"].Value = id;
            report.DataSource = new List<AuditReportTypeDataViewModel> { output }; 

            // Pass the report to the view  
            //ViewData["Report"] = report;
           
            //HttpContext.Session.SetString("AuditReportId", id.ToString());
            //HttpContext.Session.SetString("Type", Type.ToString());

            return View(report);
        }

        [HttpPost]
		public async Task<ActionResult> AuditCount()
		{
			IEnumerable<dynamic> AuditCountByStatus = await _internalAuditSchedulesAppService.AuditCountByStatus();

			if (AuditCountByStatus.Count() != 0)
			{
				ViewBag.Active = AuditCountByStatus.Where(c => c.Status != 6).Sum(c => c.auditCount);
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
			return PartialView("_AuditCount");
		}

		[HttpPost]
		public async Task<ActionResult> AuditChartYTD()
		{
			IEnumerable<dynamic> AuditData = await _internalAuditSchedulesAppService.AuditChartYTD();

            if (AuditData.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in AuditData)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "a" && ser.Key != "Period")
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

            return PartialView("_AuditChartYTD");
		}

		[HttpPost]
		public async Task<ActionResult> ByAuditFindingClassification()
		{
			IEnumerable<dynamic> ClassificationData = await _internalAuditSchedulesAppService.ByAuditFindingClassificationChart();

            if (ClassificationData.Count() != 0)
            {
                
                ViewBag.Classification = JsonConvert.SerializeObject(ClassificationData);

            }

            return PartialView("_ByAuditFindingClassification");
		}

        public static object[] ApexDataYTD(dynamic chartdata, string Key)
        {

            object[] array = new object[chartdata.Count];
            int k = 0;
            foreach (var item in chartdata)
            {
                foreach (var itm in item)
                {
                    if (itm.Key == Key)
                    {
                        array[k] = itm.Value;
                        k++;
                    }

                }
            }

            return array;
        }



        public static object[] ChartDataYTD(dynamic chartdata)
		{

			object[] array = new object[chartdata.Count + 1];

			for (int i = 0; i < 1; i++)
			{
				IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
				object[] array1 = new object[anonymousDictionary.Count - 1];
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
				object[] array1 = new object[anonymousDictionary.Count - 1];

				int k = -1;
				foreach (var item in anonymousDictionary)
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
        public async Task<PartialViewResult> SendEmail()
        {
            ViewBag.UserList = await _internalAuditSchedulesAppService.UserListWithDepartment();

            return PartialView("_SendEmail");

        }
             
        public async Task<ActionResult> GetAllAuditReport()
        {
            var model = new InternalAuditScheduleReportFilter()
            {
                AuditCriteria = await _ltAuditCriteriaRepository.GetAll().Select(x => new AuditCriteriaDto
                {
                    Id = x.Id,
                    AuditCriteriaName = x.AuditCriteriaName
                }).ToListAsync(),
				Department = await _organizationUnitRepository.GetAll().Select(x=> new DepartmentDto
				{
					Id=x.Id,
					DisplayName  = x.DisplayName
				}).ToListAsync()

            };
            //var getInternalAuditScheduleForViewDto = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForViewDateWise(fdate, todate);
            //         return Json(getInternalAuditScheduleForViewDto);
            return View(model);
        }
		[HttpGet]
		public async Task<JsonResult> GetAllAuditReportFF(DateTime? fdate, DateTime? todate,int? departmentIds,int? auditCriteriaIds)
		{
			var getInternalAuditScheduleForViewDto = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForViewDateWise((DateTime)fdate, (DateTime)todate, (int)departmentIds, (int)auditCriteriaIds);
			return Json(getInternalAuditScheduleForViewDto);
		}

	}
}