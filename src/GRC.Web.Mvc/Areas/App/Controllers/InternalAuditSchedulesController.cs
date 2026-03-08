using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Organizations;
using DevExpress.DashboardWeb;
using DevExpress.XtraReports.UI;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Authorization;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.BCM.Dtos;
using GRC.DocumentControl.Dtos;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.QMS.InternalAudit.Question;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using GRC.MRM;
using GRC.Organizations;
using GRC.RiskManagement;
using GRC.Web.Areas.App.DataSources;
using GRC.Web.Areas.App.Models.InternalAuditPlans;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using GRC.Web.Session;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;

namespace GRC.Web.Areas.App.Controllers
{
	[Area("App")]
	[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules)]
	public partial class InternalAuditSchedulesController : GRCControllerBase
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
        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;
        private readonly IPerRequestSessionCache _sessionCache;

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

		public InternalAuditSchedulesController(IInternalAuditPlansAppService internalAuditPlansAppService,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IRepository<User, long> userRepository, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriaRepository, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<LTAuditType, int> lookup_ltAuditTypeRepository, IRisksAppService risksAppService, IManagementReviewsAppService managementReviewsAppService, IPerRequestSessionCache sessionCache)
		{
			_internalAuditSchedulesAppService = internalAuditSchedulesAppService;
			_internalAuditPlansAppService = internalAuditPlansAppService;
            _sessionCache = sessionCache;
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
			ViewBag.Auditor = await _internalAuditSchedulesAppService.IsUserAuditorOrMR(AbpSession.UserId.Value);

			return View(filteredInternalAuditSchedules);

		}

		/// <summary>
		/// Returns dashboard statistics as JSON for dynamic loading via AJAX
		/// </summary>
		[HttpGet]
        public async Task<JsonResult> GetDashboardStats()
        {
            try
            {
                // Fetch data using the same methods as ViewComponent
                var classification = await _internalAuditSchedulesAppService.ByAuditFindingClassification();
                var auditCountByStatus = await _internalAuditSchedulesAppService.AuditCountByStatus();
                var auditCount = await _internalAuditSchedulesAppService.AuditCount();

                // Fix CS1977: Cast to IEnumerable<dynamic> to allow lambda usage
                var classificationList = ((IEnumerable<dynamic>)classification).ToList();
                var auditCountByStatusList = ((IEnumerable<dynamic>)auditCountByStatus).ToList();
                var auditCountList = ((IEnumerable<dynamic>)auditCount).ToList();

                // Calculate stats
                var stats = new
                {
                    Major = classificationList.Where((Func<dynamic, bool>)(c => c.classification == 1)).Sum(c => (int)c.classificationCount),
                    Minor = classificationList.Where((Func<dynamic, bool>)(c => c.classification == 2)).Sum(c => (int)c.classificationCount),
                    Active = auditCountByStatusList.Where((Func<dynamic, bool>)(c => c.Status < 6)).Sum(c => (int)c.auditCount),
                    Completed = auditCountByStatusList.Where((Func<dynamic, bool>)(c => c.Status > 5)).Sum(c => (int)c.auditCount),
                    Financial = auditCountList.Where((Func<dynamic, bool>)(c => c.type == 3 || c.type == 5 || c.type == 6)).Sum(c => (int)c.auditCount),
                    Operational = auditCountList.Where((Func<dynamic, bool>)(c => c.type == 2)).Sum(c => (int)c.auditCount)
                };

                return Json(new { success = true, data = stats });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

		/// <summary>
		/// Returns audit schedule calendar data for the new Audit Schedule tab
		/// </summary>
		[HttpGet]
        public async Task<JsonResult> GetScheduleCalendarData(int? auditTypeId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                var input = new GetScheduleCalendarInput
                {
                    AuditTypeId = auditTypeId,
                    FromDate = fromDate,
                    ToDate = toDate
                };

                var result = await _internalAuditSchedulesAppService.GetScheduleCalendarData(input);
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

		/// <summary>
		/// Returns all audit types for the dropdown filter
		/// </summary>
		[HttpGet]
        public async Task<JsonResult> GetAuditTypesForFilter()
        {
            try
            {
                var auditTypes = await _internalAuditSchedulesAppService.GetAllAuditTypes();
                return Json(new { success = true, data = auditTypes });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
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

		#region Audit Intelligent Hub

		public async Task<ActionResult> IntelligentHub()
		{
			return View();
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubFilterData()
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubFilterData();
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubList(int? year, int? quarter, long? departmentId, int? auditTypeId, string searchText)
		{
			try
			{
				var input = new GetAuditHubListInput { Year = year, Quarter = quarter, DepartmentId = departmentId, AuditTypeId = auditTypeId, SearchText = searchText };
				var result = await _internalAuditSchedulesAppService.GetAuditHubList(input);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubSelection(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubSelection(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubTeam(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubTeam(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubNonconformities(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubNonconformities(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubOFIs(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubOFIs(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubMaturity(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubMaturity(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubSummary(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubSummary(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubStats(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubStats(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubRisk(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubRisk(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubRecommendations(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubRecommendations(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubTimeline(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubTimeline(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		[HttpGet]
		public async Task<JsonResult> GetAuditHubCompare(int scheduleId)
		{
			try
			{
				var result = await _internalAuditSchedulesAppService.GetAuditHubCompare(scheduleId);
				return Json(new { success = true, data = result });
			}
			catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
		}

		#endregion

		[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create, AppPermissions.Pages_InternalAuditSchedules_Edit)]
		public async Task<ActionResult> CreateOrEdit(int? id)
		{
			// Single AppService call to get ALL data needed for the view - NO repository calls
			var viewModelData = await _internalAuditSchedulesAppService.GetAuditScheduleViewModelData(id);

			// Map AppService DTOs to ViewModel structure for compatibility with existing view
			var viewModel = new CreateOrEditInternalAuditScheduleViewModel()
			{
				InternalAuditSchedule = viewModelData.InternalAuditSchedule,
				AuditType = viewModelData.AuditTypeId,
				AuditTypes = viewModelData.AuditTypes, // NEW - For dynamic dropdown
				AuditTypesSelectList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(viewModelData.AuditTypes ?? new List<LTAuditTypeDto>(), "Id", "DefaultAuditTypeName", viewModelData.AuditTypeId),
				DepartmentData = viewModelData.Departments.Select(d => new DepartmentHierarchyItem
				{
					Id = d.Id,
					ParentId = d.ParentId,
					DepartmentId = d.DepartmentId,
					DisplayName = d.DisplayName,
					HasChildren = d.HasChildren,
					Expanded = d.Expanded,
					Selectable = d.Selectable
				}).ToList(),
				CriteriaData = viewModelData.AuditCriteria.Select(c => new AuditCriteriaItem
				{
					Id = c.Id,
					DisplayName = c.DisplayName,
					AuditTypeId = c.AuditTypeId,
					AuditTypeName = c.AuditTypeName
				}).ToList(),
				MemberedOrganizationUnits = viewModelData.SelectedDepartments ?? new List<long>(),
				MemberedAuditCriteria = viewModelData.SelectedCriteria ?? new List<int>()
			};

			return View("CreateOrEdit", viewModel);
		}

		[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create, AppPermissions.Pages_InternalAuditSchedules_Edit)]
		public async Task<PartialViewResult> CreateOrEditByAudit(int? id, int auditTypeId)
		{
			GetInternalAuditScheduleForEditOutput getInternalAuditScheduleForEditOutput;
			List<OrganizationUnit> OrganizationUnits = _organizationUnitRepository.GetAllList();
			List<LTAuditCriteriaLTAuditTypeLookupTableDto> AuditCriterias = await _internalAuditSchedulesAppService.GetAuditCriteriasByType(auditTypeId);
			List<long> MemberedOrganizationUnits = null;
			List<int> MemberedAuditCriteria = null;

			if (id.HasValue)
			{
				getInternalAuditScheduleForEditOutput = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForEdit(new EntityDto { Id = (int)id });
				MemberedAuditCriteria = await _internalAuditSchedulesAppService.GetMemberedAuditCriteria(id.Value);
				MemberedOrganizationUnits = await _internalAuditSchedulesAppService.GetMemberedOrganizationUnits(id.Value);
			}
			else
			{
				getInternalAuditScheduleForEditOutput = new GetInternalAuditScheduleForEditOutput
				{
					InternalAuditSchedule = new CreateOrEditInternalAuditScheduleDto()
				};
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
			var data = ViewComponent("ByAudit", new { auditPlanId = auditPlanId, IsList = true });
			return data;
		}
		[HttpPost]
		public async Task<ViewComponentResult> GetSignature()
		{
			return ViewComponent("UserSignature");
		}
		[HttpPost]
		public async Task<ActionResult> GetReport(int? auditPlanid, int Ischart, int Type, bool IsReport = false)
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

		[AbpMvcAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create)]
		public async Task<PartialViewResult> CreateMultipleAuditsModal(int sourceAuditId)
		{
			// Load source audit data to display in modal
		//	var sourceAudit = await _internalAuditSchedulesAppService.GetAuditTemplateData(sourceAuditId);

			var viewModel = new CreateOrEditInternalAuditScheduleViewModel();
			// You can add source audit data to viewModel if needed for display
			// For now, JavaScript will load it via the GetAuditTemplateData API

			return PartialView("_CreateMultipleAuditsModal", viewModel);
		}

		[HttpPost]
		public async Task<ViewComponentResult> GetNewChart(int? PlanId, int? id, int Type)
		{


			return ViewComponent("BySubClause", new { auditPlanId = PlanId, ClauseId = id, Type = Type });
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
							serie.Data = ChartDataYTD(DepartmentData, ser.Key);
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


		public async Task<ActionResult> Report(int id, int Type)
		{
            var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
            var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
            var uiCulture = requestCulture?.RequestCulture.UICulture.Name;
            var report = new PredefinedReports.AuditReport();
            var toc = report.Bands.SelectMany(b => b.Controls.OfType<XRTableOfContents>()).FirstOrDefault();

            if (uiCulture == "en" || uiCulture== "en-GB")
			{
                var output = await _internalAuditSchedulesAppService.GetAuditReport(id, Type);
                report.DataSource = new List<AuditReportTypeDataViewModel> { output };
                return View(report);
            }
			else
			{

                var output = await _internalAuditSchedulesAppService.GetAuditReport(id, Type);
                report.DataSource = new List<AuditReportTypeDataViewModel> { output };
                report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
                toc.LevelTitle.Text = "فهرس المحتويات";
                toc.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                // Page Info localization
                var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
                if (pageInfo != null)
                {
                    pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                    
                    // Convert numbers to Arabic digits (٠١٢٣٤٥٦٧٨٩)
                    pageInfo.BeforePrint += (sender, e) =>
                    {
                        var info = sender as XRPageInfo;
                        if (info != null)
                        {
                            string ConvertToArabicDigits(string input)
                            {
                                return input.Replace('0', '٠')
                                            .Replace('1', '١')
                                            .Replace('2', '٢')
                                            .Replace('3', '٣')
                                            .Replace('4', '٤')
                                            .Replace('5', '٥')
                                            .Replace('6', '٦')
                                            .Replace('7', '٧')
                                            .Replace('8', '٨')
                                            .Replace('9', '٩');
                            }
                            info.Text = ConvertToArabicDigits(info.Text);
                        }
                    };
                }
                return View(report);
            }
            //       var output = await _internalAuditSchedulesAppService.GetAuditReport(id, Type);
            //       khubaib
            //  var reportdata = await _risksAppService.GetTestTReport();


            //	var report = new PredefinedReports.AuditReport();
            //       khubaib
            //using (var ms = new MemoryStream(reportdata.Report.ReportLayout))
            //{
            //    report.LoadLayoutFromXml(ms);
            //}
            // Set the parameter value  
            //    report.Parameters["ReportId"].Value = id;
            //   report.DataSource = new List<AuditReportTypeDataViewModel> { output };
            //       khubaib
            // Pass the report to the view  
            //ViewData["Report"] = report;

            //HttpContext.Session.SetString("AuditReportId", id.ToString());
            //HttpContext.Session.SetString("Type", Type.ToString());

          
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
							serie.Data = ChartDataYTD(AuditData, ser.Key);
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

		public static object[] ChartDataYTD(dynamic chartdata, string Key)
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

		/// <summary>
		/// Send email with uploaded plan file attachment (when isPlanUpload = 2)
		/// </summary>
		public async Task<PartialViewResult> SendPlanFileEmail(int planId)
		{
			ViewBag.UserList = await _internalAuditSchedulesAppService.UserListWithDepartment();
			ViewBag.PlanId = planId;

			// Get the plan file info using AppService
			var planFileInfo = await _internalAuditPlansAppService.GetPlanFileInfo(planId);
			if (planFileInfo != null)
			{
				ViewBag.PlanFileName = planFileInfo.FileName + planFileInfo.FileExtension;
				ViewBag.PlanFilePath = planFileInfo.FilePath;
			}

			return PartialView("_SendPlanFileEmail");
		}

		public async Task<ActionResult> GetAllAuditReport()
		{
			var filterData = await _internalAuditSchedulesAppService.GetAuditReportFilterData();

			var model = new InternalAuditScheduleReportFilter()
			{
				AuditCriteria = filterData.AuditCriteria,
				Department = filterData.Department
			};

			return View(model);
		}
		[HttpGet]
		public async Task<JsonResult> GetAllAuditReportFF(DateTime? fdate, DateTime? todate, long? departmentIds, int? auditCriteriaIds)
		{

			var getInternalAuditScheduleForViewDto = await _internalAuditSchedulesAppService.GetInternalAuditScheduleForViewDateWise(fdate, todate, departmentIds, auditCriteriaIds);
			return Json(getInternalAuditScheduleForViewDto);
		}
		public async Task<ActionResult> ArabicReport(int? Culture)
		{

			var report = new CheckTestReport();
			if (Culture != null)
			{
				//Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
				//Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
				var sd = new CheckArbicDto
				{
					araDisplay = "Abccccdsdfsdfsdf",
					araDisplayName = "English Language",
					araName = "Khusdfsdfsdfsdfsd"
				};
				report.DataSource = new List<CheckArbicDto> { sd };
				//            report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.No;
				//            report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.No;
				//report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
				//            report.ApplyLocalization(Thread.CurrentThread.CurrentCulture);
				//   report.FindControl.OfType<DevExpress.XtraReports.UI.XRLabel>().ToList().ForEach(label =>
				//{
				//	label.Font = new System.Drawing.Font("Arial", 10); // Set your desired font here
				//});
				return View(report);
			}
			else
			{
				//var culture = new CultureInfo("ar-SA");
				Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
				Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
				//culture.DateTimeFormat.Calendar = new HijriCalendar();
				//// ✅ Convert all digits to Arabic (٠١٢٣٤٥٦٧٨٩)
				//culture.NumberFormat.DigitSubstitution = DigitShapes.NativeNational;
				//culture.NumberFormat.NativeDigits = new[] { "٠", "١", "٢", "٣", "٤", "٥", "٦", "٧", "٨", "٩" };

				//culture.DateTimeFormat.ShortDatePattern = "dd MMMM yyyy هـ";
				//culture.DateTimeFormat.LongDatePattern = "dd MMMM yyyy هـ";
				//DateTime now = DateTime.Now;
				//string arabicDate = now.ToString("dd MMMM yyyy هـ", culture); // Example: ١٤ جمادى الأولى ١٤٤٧ هـ

				var arabic = new CheckArbicDto
				{
					araDisplay = "أهّل استدعى ثم لكل, ثمّة الأحمر الفرنسي كل نفس",
					araDisplayName = "عرض الاختبار",
					araName = "الثانية والكوري والفرنسي, ذات العالمي الأوضاع كل"
				};
				report.DataSource = new List<CheckArbicDto> { arabic };
				report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
				report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
				report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
				return View(report);
			}
		}
			[HttpPost]
			public async Task<PartialViewResult> StartCommunicationModal(int internalAuditPlanChecklistId, string selectedQuestionGuids)
			{
				// Get the checklist data using AppService (not repository directly)
				var checklist = await _internalAuditPlansAppService.GetChecklistDataForCommunication(internalAuditPlanChecklistId);
				var questionGuidsList = selectedQuestionGuids.Split(',').Where(g => !string.IsNullOrEmpty(g)).ToList();

            // Get user list with department hierarchy for EJS DropdownTree
            var userList = await _internalAuditSchedulesAppService.UserListWithDepartment();
            ViewBag.UserList = userList;

				// Parse JSON to get question details
				List<QuestionDetailDto> questionDetails = new List<QuestionDetailDto>();

				if (!string.IsNullOrEmpty(checklist.JsonData))
				{
					try
					{
						if (checklist.Type == 1) // Clause-based
						{
							var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);
							foreach (var questionGuid in questionGuidsList)
							{
								foreach (var master in masters)
								{
									if (master.Clauses == null) continue;

									foreach (var clause in master.Clauses)
									{
										if (clause.Questions == null) continue;

										var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
										if (question != null)
										{
											questionDetails.Add(new QuestionDetailDto
											{
												QuestionGuid = questionGuid,
												QuestionText = question.Question,
												ClauseOrProcess = clause.ClauseName
											});
											break;
										}
									}
								}
							}
						}
						else if (checklist.Type == 2) // Process-based
						{
							var departments = JsonConvert.DeserializeObject<List<GRC.InternalAudit.InternalAuditPlansAppService.DepartmentDto>>(checklist.JsonData);
							foreach (var questionGuid in questionGuidsList)
							{
								foreach (var dept in departments)
								{
									if (dept.Processes == null) continue;

									foreach (var process in dept.Processes)
									{
										if (process.Questions == null) continue;

										var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == questionGuid);
										if (question != null)
										{
											questionDetails.Add(new QuestionDetailDto
											{
												QuestionGuid = questionGuid,
												QuestionText = question.Question,
												ClauseOrProcess = process.ProcessName
											});
											break;
										}
									}
								}
							}
						}
					}
					catch (Exception ex)
					{
						// Log error but continue
						Logger.Error("Error parsing checklist JSON for Start Communication modal", ex);
					}
				}

				var viewModel = new StartCommunicationViewModel
				{
					InternalAuditPlanChecklistId = internalAuditPlanChecklistId,
					SelectedQuestionGuids = questionGuidsList,
					QuestionDetails = questionDetails
				};

				return PartialView("_StartCommunicationModal", viewModel);
			}

			//private async Task<List<DocumentManagementUserLookupTableDto>> GetUserListWithDepartment()
			//{
			//	// Get all active users with their departments
			//	var users = await _userRepository.GetAll()
			//		.Where(u => u.IsActive)
			//		.Select(u => new
			//		{
			//			u.Id,
			//			u.Name,
			//			u.Surname,
			//			u.EmailAddress,
			//			DepartmentId = u.OrganizationUnits.FirstOrDefault().OrganizationUnitId
			//		})
			//		.ToListAsync();

			//	var userList = new List<DocumentManagementUserLookupTableDto>();

			//	foreach (var user in users)
			//	{
			//		userList.Add(new DocumentManagementUserLookupTableDto
			//		{
			//			Id = user.Id.ToString(),
			//			UserId = user.Id.ToString(),
			//			Fullname = $"{user.Name} {user.Surname}",
			//			DisplayName = $"{user.Name} {user.Surname}",
			//			ParentId = user.DepartmentId?.ToString(),
			//			HasTeam = false,
			//			Expanded = false,
			//			Selectable = "selectable"
			//		});
			//	}

			//	return userList;
			//}

        // ============================================
        // ByAudit Tab AJAX Endpoints
        // ============================================

        [HttpPost]
        public async Task<JsonResult> GetConversationTimeline([FromBody] GetConversationTimelineInput input)
        {
            var result = await _internalAuditPlansAppService.GetConversationTimeline(input);
            return Json(result);
        }

        [HttpPost]
        public async Task<JsonResult> GetComplianceMatrix([FromBody] GetComplianceMatrixInput input)
        {
            var result = await _internalAuditPlansAppService.GetComplianceMatrix(input);
            return Json(result);
        }

        [HttpPost]
        public async Task<JsonResult> GetKanbanData([FromBody] GetKanbanDataInput input)
        {
            var result = await _internalAuditPlansAppService.GetKanbanData(input);
            return Json(result);
        }

        [HttpPost]
        public async Task<JsonResult> GetAuditAnalytics([FromBody] GetAuditAnalyticsInput input)
        {
            var result = await _internalAuditPlansAppService.GetAuditAnalytics(input);
            return Json(result);
        }

        [HttpPost]
        public async Task<JsonResult> ResolveQuestion([FromBody] ResolveQuestionInput input)
        {
            await _internalAuditPlansAppService.ResolveQuestion(input);
            return Json(new { success = true });
        }

        /// <summary>
        /// Add communication (reply) to a question with optional file attachments
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> AddCommunication([FromForm] AddCommunicationInput input)
        {
            var result = await _internalAuditPlansAppService.AddCommunication(input);
            return Json(result);
        }

        /// <summary>
        /// Approve evidence submitted by auditee
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> ApproveEvidence([FromBody] ApproveCommunicationInput input)
        {
            await _internalAuditPlansAppService.ApproveEvidence(input);
            return Json(new { success = true });
        }

        /// <summary>
        /// Reject evidence submitted by auditee
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> RejectEvidence([FromBody] RejectCommunicationInput input)
        {
            await _internalAuditPlansAppService.RejectEvidence(input);
            return Json(new { success = true });
        }

        /// <summary>
        /// Soft delete a communication message (only sender can delete their own message)
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> DeleteCommunication([FromBody] DeleteCommunicationInput input)
        {
            await _internalAuditPlansAppService.DeleteCommunication(input);
            return Json(new { success = true });
        }

        // ============================================
        // Finding Evidence Methods for JSON-Based Storage
        // ============================================

        /// <summary>
        /// Upload finding evidence file to Azure Blob Storage (JSON-based)
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> UploadFindingFile([FromForm] UploadFindingFileInput input)
        {
            var result = await _internalAuditPlansAppService.UploadFindingFile(input);
            return Json(result);
        }

        /// <summary>
        /// Delete finding file from Azure Blob Storage and JSON
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> DeleteFindingFile(int checklistId, string questionGuid, string findingGuid, string filePath)
        {
            await _internalAuditPlansAppService.DeleteFindingFile(checklistId, questionGuid, findingGuid, filePath);
            return Json(new { success = true });
        }

        // ============================================
        // Communication File Download Methods
        // ============================================

        /// <summary>
        /// Get a secure download URL for a communication file
        /// Returns a SAS URL with 60-minute expiry
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetCommunicationFileUrl(string filePath)
        {
            var result = await _internalAuditPlansAppService.GetCommunicationFileUrl(filePath);
            return Json(result);
        }

        /// <summary>
        /// Download a communication file directly
        /// Returns the file content for download/view
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> DownloadCommunicationFile(string filePath)
        {
            var result = await _internalAuditPlansAppService.DownloadCommunicationFile(filePath);
            return File(result.FileContent, result.ContentType, result.FileName);
        }

        /// <summary>
        /// View a communication file inline (for images, PDFs)
        /// Returns the file content with inline disposition
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ViewCommunicationFile(string filePath)
        {
            var result = await _internalAuditPlansAppService.DownloadCommunicationFile(filePath);

            // Set content disposition to inline for viewing in browser
            Response.Headers.Add("Content-Disposition", $"inline; filename=\"{result.FileName}\"");

            return File(result.FileContent, result.ContentType);
        }

        // ============================================
        // Audit Schedule Approval Methods
        // ============================================

        /// <summary>
        /// Returns the Send For Approval modal with user list for workflow builder
        /// </summary>
        public async Task<PartialViewResult> SendForApprovalModal(int? auditTypeId, DateTime? fromDate, DateTime? toDate)
        {
            // Get user list with department hierarchy for EJS DropdownTree
            var userList = await _internalAuditSchedulesAppService.UserListWithDepartment();

            // Get login information for tenant logo
            var loginInfo = await _sessionCache.GetCurrentLoginInformationsAsync();

            var viewModel = new SendForApprovalViewModel
            {
                AuditTypeId = auditTypeId,
                FromDate = fromDate ?? DateTime.Now.AddMonths(-6),
                ToDate = toDate ?? DateTime.Now.AddMonths(6),
                UserList = userList.ToList(),
                LoginInformations = loginInfo
            };

            return PartialView("_SendForApprovalModal", viewModel);
        }

        /// <summary>
        /// Sends the filtered audit schedule for approval
        /// </summary>
        [HttpPost]
        public async Task<JsonResult> SendScheduleForApproval([FromBody] SendScheduleForApprovalInput input)
        {
            try
            {
                var result = await _internalAuditSchedulesAppService.SendScheduleForApproval(input);
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Gets the approval history for Audit Schedule
        /// </summary>
        [HttpGet]
        public async Task<JsonResult> GetApprovalHistory(string filter, int skipCount = 0, int maxResultCount = 10, string sorting = null)
        {
            try
            {
                var input = new GetAuditScheduleApprovalHistoryInput
                {
                    Filter = filter,
                    SkipCount = skipCount,
                    MaxResultCount = maxResultCount,
                    Sorting = sorting
                };

                var result = await _internalAuditSchedulesAppService.GetApprovalHistory(input);
                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
	}
}