using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.UI;
using Azure;
using Azure.AI.OpenAI;
using DevExpress.DashboardWeb;
using DevExpress.ExpressApp;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Native;
using DevExpress.XtraReports.Native.CodeCompletion;
using DevExpress.XtraReports.Native.CodeCompletion;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.UI;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Packaging;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.Configuration;
using GRC.Inspection.Dtos;
using GRC.Inspection.Dtos;
using GRC.LookUps.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.MultiTenancy;
using GRC.MultiTenancy.Dto;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using GRC.OrganizationContext;
using GRC.OrganizationContext;
using GRC.RiskManagement.Dtos;
using GRC.Storage;
using GRC.Web.Areas.App.Models.Objectives;
using GRC.Web.Areas.App.Models.RiskAppetites;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using NPOI.HSSF.Record;
using OpenAI.Chat;
using Syncfusion.HtmlConverter;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Interactive;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static DevExpress.XtraPrinting.Native.ExportOptionsPropertiesNames;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Objectives)]
    public class ObjectivesController : GRCControllerBase
    {
        private readonly IObjectivesAppService _objectivesAppService;
        private readonly IRepository<AgendaTask> _agendaTaskRepository;
        private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IHostEnvironment _env;
        private readonly IApplicationCommentsesAppService _applicationCommentsesAppService;
        private readonly ITodolistsAppService _todolistsAppService;
        private readonly IRepository<CorporateObjective> _corporateObjectiveRepository;
        private readonly IRepository<LinkedCorporateObjective> _linkedCorporateObjectiveRepository;
        private readonly IRepository<KeyResult> _keyResultRepository;
        private readonly IRepository<LinkedObjective> _linkedObjectiveRepository;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly TenantManager _tenantManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAbpSession _abpSession;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly ICurrentUnitOfWorkProvider _currentUnitOfWork;
        private readonly IBinaryObjectManager _binaryObjectManager;
        private const string LeftBorderTag = "FakeLeftBorder";
        public ObjectivesController(IAbpSession abpSession, IHttpContextAccessor httpContextAccessor, TenantManager tenantManager, IAppConfigurationAccessor configurationAccessor, IRepository<LinkedObjective> linkedObjectiveRepository, IRepository<KeyResult> keyResultRepository, IRepository<LinkedCorporateObjective> linkedCorporateObjectiveRepository, IRepository<CorporateObjective> corporateObjectiveRepository, ITodolistsAppService todolistsAppService, IApplicationCommentsesAppService applicationCommentsesAppService, IHostEnvironment env, IRepository<User, long> lookup_userRepository, IRepository<ApplicationComments> applicationCommentsRepository, IRepository<AgendaTask> agendaTaskRepository, IObjectivesAppService objectivesAppService, IUnitOfWorkManager unitOfWorkManager,
        ICurrentUnitOfWorkProvider currentUnitOfWork, IBinaryObjectManager binaryObjectManager)
        {
            _appConfiguration = configurationAccessor.Configuration;
            _objectivesAppService = objectivesAppService;
            _agendaTaskRepository = agendaTaskRepository;
            _tenantManager = tenantManager;
            _applicationCommentsRepository = applicationCommentsRepository;
            _lookup_userRepository = lookup_userRepository;
            _env = env;
            _applicationCommentsesAppService = applicationCommentsesAppService;
            _todolistsAppService = todolistsAppService;
            _corporateObjectiveRepository = corporateObjectiveRepository;
            _linkedCorporateObjectiveRepository = linkedCorporateObjectiveRepository;
            _keyResultRepository = keyResultRepository;
            _linkedObjectiveRepository = linkedObjectiveRepository;
            _httpContextAccessor = httpContextAccessor;
            _abpSession = abpSession;
            _unitOfWorkManager = unitOfWorkManager;
            _currentUnitOfWork = currentUnitOfWork;
            _binaryObjectManager = binaryObjectManager;
        }

        public async Task<ActionResult> Index()
        {
            var model = new ObjectivesViewModel
            {
                FilterText = "",
                ObjectiveLevelList =  await _objectivesAppService.GetAllObjectiveLevelForDropdown(),
                OrganizationUnitList = await _objectivesAppService.GetAllObjectiveDepartmentForDropdown()
            };

            return View(model);
        }

        public ActionResult Setup()
        {

            var model = new ObjectivesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<ActionResult> StrategyHub(int? id)
        {
            GetObjectiveForEditOutput getObjectiveForEditOutput;


            if (id.HasValue)
            {
                getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int)id });

            }
            else
            {
                getObjectiveForEditOutput = new GetObjectiveForEditOutput
                {
                    Objective = new CreateOrEditObjectiveDto(),

                };
                getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
                getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;

            }


            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                Objective = getObjectiveForEditOutput.Objective,
                //   TenantStrategy = ObjectMapper.Map<TenantEditStrategyDto>(_tenantManager.GetById(AbpSession.TenantId.Value)),
                StrategyHubOrganizationUnitList = await _objectivesAppService.GetAllCompaniesForTableDropdown(),

            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<JsonResult> GetOrganizationUnitDetails(long id)
        {
            try
            {
                var organizationUnit = await _objectivesAppService.GetOrganizationUnitDetailsById(id);

                return Json(new
                {
                    success = true,
                    data = organizationUnit
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        public async Task<PartialViewResult> MasterStrategyHubSelection(int? id,long? organizationUnitId)
        {


            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                KeyResult = await _objectivesAppService.MasterStrategyHub(id, organizationUnitId),

            };




            return PartialView("_MasterStrategyHubSelection", viewModel);
        }
        public async Task<PartialViewResult> MasterStrategyHub(long? organizationUnitId)
        {
            // Get Vision, Mission, Values from Objectives table instead of tenant table
            var organizationStrategy = new TenantEditStrategyDto();
            if (organizationUnitId.HasValue)
            {
                var organizationData = await _objectivesAppService.GetOrganizationUnitDetailsById(organizationUnitId.Value);
                if (organizationData != null)
                {
                    organizationStrategy.Vision = organizationData.Vision ?? "";
                    organizationStrategy.Mission = organizationData.Mission ?? "";
                    organizationStrategy.Values = organizationData.Values ?? "";
                }
            }

            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                SpaceList = await _objectivesAppService.GetAllStrategy(),
                TenantStrategy = organizationStrategy,
            };

            return PartialView("_MasterStrategyHub", viewModel);
        }



        [AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetObjectiveForEditOutput getObjectiveForEditOutput;
            List<ObjectiveUserLookupTableDto> ObjectiveUserList = null;
            List<CreateOrEditObjectiveDto> task = new List<CreateOrEditObjectiveDto>();
            CreateOrEditObjectiveDto Singletask = new CreateOrEditObjectiveDto();
            List<int> CorporateObjective = null;


            if (id.HasValue)
            {
                getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int)id });
                //ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdownByDepartment(getObjectiveForEditOutput.Objective.OrganizationUnitId.Value);
                //task = ObjectMapper.Map<List<CreateOrEditKeyResultDto>>(from m in _agendaTaskRepository.GetAll()
                //														 where m.MasterRecordId == id
                //														 select m).ToList();
                //CorporateObjective = (from m in _linkedCorporateObjectiveRepository.GetAll()
                //					  where m.ObjectiveId == id
                //					  select m.Id).ToList();
            }
            else
            {
                getObjectiveForEditOutput = new GetObjectiveForEditOutput
                {
                    Objective = new CreateOrEditObjectiveDto()
                };
                ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdown();
                getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
                getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;

            }


            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                Objective = getObjectiveForEditOutput.Objective,
                ObjectiveLevelLevelName = getObjectiveForEditOutput.ObjectiveLevelLevelName,
                OrganizationUnitDisplayName = getObjectiveForEditOutput.OrganizationUnitDisplayName,
                UserName = getObjectiveForEditOutput.UserName,
                TblTeamTeamName = getObjectiveForEditOutput.TblTeamTeamName,
                //	ObjectiveObjectiveLevelList = await _objectivesAppService.GetAllObjectiveLevelForTableDropdown(),
                ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
                ObjectiveUserList = await _objectivesAppService.UserListWithDepartment(),// await _objectivesAppService.GetAllUserForTableDropdown(),
                ObjectiveTblTeamList = await _objectivesAppService.GetAllTblTeamForTableDropdown(),
                KeyResult = task,
                CorporateObjectiveList = await _objectivesAppService.GetAllCorporateObjectiveForTableDropdown(),
                KeyResultSingle = Singletask,
                LinkedCorporateObjective = CorporateObjective

            };

            return View(viewModel);
        }
        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Strategy");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
        }

        /// <summary>
        /// Comprehensive Visual Report - All-in-one objectives report with tree, charts, timeline, and tables
        /// </summary>
        public async Task<ActionResult> ComprehensiveReport()
        {
            var viewModel = new ComprehensiveReportViewModel();

            // Get hierarchical strategy data
            var strategies = await _objectivesAppService.GetAllData();
            viewModel.Strategies = strategies ?? new List<MRM.Dtos.DashboardStrategyDto>();
            viewModel.HierarchyJson = JsonConvert.SerializeObject(strategies);

            // Get department distribution data
            IEnumerable<dynamic> deptData = await _objectivesAppService.ByObjectiveDepartmentCount();
            if (deptData != null && deptData.Any())
            {
                viewModel.DepartmentCountsJson = JsonConvert.SerializeObject(deptData.Select(c => (int)c.Series).ToArray());
                viewModel.DepartmentLabelsJson = JsonConvert.SerializeObject(deptData.Select(c => (string)c.DisplayName).ToArray());
            }

            // Get level distribution data
            IEnumerable<dynamic> levelData = await _objectivesAppService.ByObjectiveLevelCount();
            if (levelData != null && levelData.Any())
            {
                viewModel.LevelCountsJson = JsonConvert.SerializeObject(levelData.Select(c => (int)c.Series).ToArray());
                viewModel.LevelLabelsJson = JsonConvert.SerializeObject(levelData.Select(c => (string)c.LevelName).ToArray());
            }

            // Get all objectives for summary statistics
            var allObjectives = await _objectivesAppService.GetAll(new GetAllObjectivesInput
            {
                MaxResultCount = int.MaxValue,
                SkipCount = 0
            });

            if (allObjectives?.Items != null)
            {
                viewModel.AllObjectives = allObjectives.Items.ToList();
                viewModel.TotalObjectives = allObjectives.TotalCount;

                // Calculate status counts
                viewModel.CompletedCount = allObjectives.Items.Count(o => o.Objective?.Status == 4 || o.Objective?.Progress == 100);
                viewModel.InProgressCount = allObjectives.Items.Count(o => o.Objective?.Status == 2 || (o.Objective?.Progress > 0 && o.Objective?.Progress < 100));
                viewModel.NotStartedCount = allObjectives.Items.Count(o => o.Objective?.Status == 1 || o.Objective?.Progress == 0 || o.Objective?.Progress == null);

                // At risk: in progress but past due date
                viewModel.AtRiskCount = allObjectives.Items.Count(o =>
                    o.Objective?.DueDate.HasValue == true &&
                    o.Objective.DueDate.Value < DateTime.Now &&
                    o.Objective?.Progress < 100);

                // On track: in progress and on schedule
                viewModel.OnTrackCount = allObjectives.Items.Count(o =>
                    o.Objective?.Progress > 0 &&
                    o.Objective?.Progress < 100 &&
                    (o.Objective?.DueDate == null || o.Objective.DueDate.Value >= DateTime.Now));

                // Overdue: past due date and not completed
                viewModel.OverdueCount = allObjectives.Items.Count(o =>
                    o.Objective?.DueDate.HasValue == true &&
                    o.Objective.DueDate.Value < DateTime.Now &&
                    o.Objective?.Status != 4 &&
                    o.Objective?.Progress < 100);

                // Average progress
                var progressValues = allObjectives.Items
                    .Where(o => o.Objective?.Progress.HasValue == true)
                    .Select(o => o.Objective.Progress.Value);
                viewModel.AverageProgress = progressValues.Any() ? (decimal)progressValues.Average() : 0;

                // Total budget - property not available on ObjectiveDto
                viewModel.TotalBudget = 0;

                // Build timeline data for Gantt
                var timelineData = allObjectives.Items
                    .Where(o => o.Objective?.FromDate.HasValue == true || o.Objective?.ToDate.HasValue == true)
                    .Select(o => new
                    {
                        id = o.Objective.Id,
                        title = o.Objective.Title ?? o.Objective.Description,
                        start = o.Objective.FromDate?.ToString("yyyy-MM-dd") ?? o.Objective.StartDate?.ToString("yyyy-MM-dd"),
                        end = o.Objective.ToDate?.ToString("yyyy-MM-dd") ?? o.Objective.EndDate?.ToString("yyyy-MM-dd"),
                        progress = o.Objective.Progress ?? 0,
                        level = o.ObjectiveLevelLevelName,
                        parentId = o.Objective.ParentId,
                        status = o.Objective.Status
                    }).ToList();
                viewModel.TimelineJson = JsonConvert.SerializeObject(timelineData);
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ExportComprehensiveReportPdf([FromBody] ExportReportInput input)
        {
            try
            {
                // Get company logo as Base64 data URL (required for server-side PDF generation)
                string logoDataUrl = "";
                string companyName = "";
                if (AbpSession.TenantId.HasValue)
                {
                    var tenant = await _tenantManager.GetByIdAsync(AbpSession.TenantId.Value);
                    if (tenant != null)
                    {
                        companyName = tenant.Name;
                        if (tenant.HasLogo() && tenant.LogoId.HasValue)
                        {
                            using (CurrentUnitOfWork.SetTenantId(AbpSession.TenantId.Value))
                            {
                                var logoObject = await _binaryObjectManager.GetOrNullAsync(tenant.LogoId.Value);
                                if (logoObject != null && logoObject.Bytes != null)
                                {
                                    var base64 = Convert.ToBase64String(logoObject.Bytes);
                                    logoDataUrl = $"data:{tenant.LogoFileType};base64,{base64}";
                                }
                            }
                        }
                    }
                }

                // Get localized strings
                var reportTitle = L("ObjectivesReport");
                var generatedOnText = L("GeneratedOn");
                var filterText = L("Filter");
                var fromText = L("From");
                var toText = L("To");

                // Build filter text for header
                string filterDisplayText = null;
                if (!string.IsNullOrEmpty(input.FromDate) || !string.IsNullOrEmpty(input.ToDate))
                {
                    if (!string.IsNullOrEmpty(input.FromDate) && !string.IsNullOrEmpty(input.ToDate))
                        filterDisplayText = $"{filterText}: {input.FromDate} - {input.ToDate}";
                    else if (!string.IsNullOrEmpty(input.FromDate))
                        filterDisplayText = $"{filterText}: {fromText} {input.FromDate}";
                    else
                        filterDisplayText = $"{filterText}: {toText} {input.ToDate}";
                }

                // Build HTML content (body only - header will be in PDF template)
                var htmlContent = BuildPdfHtml(input.Objectives);

                // Convert to PDF using Syncfusion HtmlConverter with Blink engine (Chromium-based)
                var pdfBytes = await GeneratePdfFromHtml(htmlContent, logoDataUrl, companyName, reportTitle, generatedOnText, filterDisplayText);
                var fileName = $"Objectives_Report_{DateTime.Now:yyyy-MM-dd}.pdf";

                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                Logger.Error("Error generating PDF report", ex);
                return BadRequest(new { error = L("ErrorDownloadingPdf") });
            }
        }

        private string BuildPdfHtml(List<ObjectiveReportItem> objectives)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html><head>");
            sb.AppendLine("<meta charset='utf-8'>");
            sb.AppendLine("<style>");
            // Modern CSS with flexbox - fully supported by Blink (Chromium) rendering engine
            sb.AppendLine(@"
                * { box-sizing: border-box; }
                body { font-family: 'Segoe UI', Arial, Helvetica, sans-serif; font-size: 11px; color: #333; margin: 0; padding: 10px 20px; background: #fff; }

                /* Objective Card */
                .objective-card { margin-bottom: 16px; border: 1px solid #ddd; border-radius: 8px; overflow: hidden; page-break-inside: avoid; box-shadow: 0 2px 4px rgba(0,0,0,0.05); }
                .objective-header { background: linear-gradient(135deg, #000080 0%, #1a237e 100%); color: #fff; padding: 10px 15px; font-weight: bold; font-size: 13px; }
                .objective-body { padding: 15px; background: #fafbfc; border-left: 4px solid #000080; }
                .objective-title { font-size: 14px; font-weight: bold; color: #1a1a2e; margin-bottom: 10px; line-height: 1.4; }

                /* Meta Info with flexbox */
                .meta-row { display: flex; flex-wrap: wrap; gap: 20px; margin-bottom: 12px; padding: 8px 0; border-bottom: 1px dashed #ddd; }
                .meta-item { font-size: 11px; color: #555; }
                .meta-item strong { color: #333; margin-right: 4px; }

                /* Key Results Section */
                .kr-section { margin: 12px 0 0 20px; border-left: 3px solid #4169E1; border-radius: 0 8px 8px 0; background: linear-gradient(to right, #f0f4ff, #fff); overflow: hidden; }
                .kr-header { background: linear-gradient(135deg, #4169E1 0%, #5c6bc0 100%); color: #fff; padding: 8px 12px; font-weight: bold; font-size: 11px; }
                .kr-body { padding: 12px; }

                /* Key Result Item */
                .kr-item { background: #fff; border: 1px solid #e0e0e0; margin-bottom: 10px; padding: 10px 12px; border-radius: 6px; box-shadow: 0 1px 3px rgba(0,0,0,0.04); }
                .kr-item:last-child { margin-bottom: 0; }
                .kr-item-row { display: flex; align-items: flex-start; gap: 10px; }
                .kr-number { flex: 0 0 auto; width: 22px; height: 22px; background: linear-gradient(135deg, #4169E1, #5c6bc0); color: #fff; text-align: center; line-height: 22px; font-size: 10px; font-weight: bold; border-radius: 50%; }
                .kr-content { flex: 1; }
                .kr-title { font-size: 12px; font-weight: bold; color: #333; margin-bottom: 8px; }

                /* Key Result Details with flexbox */
                .kr-details { display: flex; flex-wrap: wrap; gap: 15px; margin-bottom: 10px; padding-bottom: 8px; border-bottom: 1px solid #eee; }
                .kr-detail-item { font-size: 10px; color: #666; }
                .kr-detail-item strong { color: #333; }

                /* Progress Bar */
                .progress-container { display: flex; align-items: center; gap: 10px; }
                .progress-bar { flex: 1; height: 10px; background: #e9ecef; border-radius: 5px; overflow: hidden; }
                .progress-fill { height: 100%; border-radius: 5px; transition: width 0.3s; }
                .progress-blue { background: linear-gradient(90deg, #4169E1, #7986cb); }
                .progress-green { background: linear-gradient(90deg, #28a745, #66bb6a); }
                .progress-red { background: linear-gradient(90deg, #dc3545, #e57373); }
                .progress-yellow { background: linear-gradient(90deg, #ffc107, #ffca28); }
                .progress-text { font-size: 11px; font-weight: bold; color: #333; min-width: 40px; text-align: right; }

                /* No data message */
                .no-data { text-align: center; padding: 60px 20px; color: #666; font-size: 14px; }
            ");
            sb.AppendLine("</style></head><body>");

            // Objectives content (header is in PDF template, repeats on all pages)
            if (objectives != null && objectives.Any())
            {
                // Objectives content
                int index = 1;
                foreach (var obj in objectives)
                {
                    sb.AppendLine("<div class='objective-card'>");
                    sb.AppendLine($"<div class='objective-header'>{L("Objective")} {index}</div>");
                    sb.AppendLine("<div class='objective-body'>");
                    sb.AppendLine($"<div class='objective-title'>{obj.Description}</div>");

                    // Meta info using flexbox
                    sb.AppendLine("<div class='meta-row'>");
                    sb.AppendLine($"<span class='meta-item'><strong>{L("Department")}:</strong> {obj.Department ?? "-"}</span>");
                    sb.AppendLine($"<span class='meta-item'><strong>{L("Responsibility")}:</strong> {obj.Responsibility ?? "-"}</span>");
                    sb.AppendLine($"<span class='meta-item'><strong>{L("Period")}:</strong> {FormatPeriod(obj.FromDate, obj.ToDate)}</span>");
                    sb.AppendLine($"<span class='meta-item'><strong>{L("Progress")}:</strong> {obj.Progress}%</span>");
                    sb.AppendLine("</div>");

                    // Key Results
                    if (obj.KeyResults != null && obj.KeyResults.Any())
                    {
                        sb.AppendLine("<div class='kr-section'>");
                        sb.AppendLine($"<div class='kr-header'>{L("KeyResults")} ({obj.KeyResults.Count})</div>");
                        sb.AppendLine("<div class='kr-body'>");

                        int krIndex = 1;
                        foreach (var kr in obj.KeyResults)
                        {
                            var progressColor = GetProgressColor(kr.Progress, kr.ToDate);
                            var startDisplay = FormatValueWithMetric(kr.StartValue ?? "0", kr.Metric);
                            var targetDisplay = FormatValueWithMetric(kr.TargetValue, kr.Metric);

                            sb.AppendLine("<div class='kr-item'>");
                            sb.AppendLine("<div class='kr-item-row'>");
                            sb.AppendLine($"<span class='kr-number'>{krIndex}</span>");
                            sb.AppendLine("<div class='kr-content'>");
                            sb.AppendLine($"<div class='kr-title'>{kr.Description}</div>");

                            // Details with flexbox - Always show Start, Target, Metric/ResultType, Responsibility
                            sb.AppendLine("<div class='kr-details'>");
                            sb.AppendLine($"<span class='kr-detail-item'><strong>{L("Start")}:</strong> {startDisplay}</span>");
                            sb.AppendLine($"<span class='kr-detail-item'><strong>{L("Target")}:</strong> {(string.IsNullOrEmpty(targetDisplay) || targetDisplay == "-" ? "-" : targetDisplay)}</span>");
                            sb.AppendLine($"<span class='kr-detail-item'><strong>{L("ResultType")}:</strong> {(string.IsNullOrEmpty(kr.Metric) ? "-" : kr.Metric)}</span>");
                            sb.AppendLine($"<span class='kr-detail-item'><strong>{L("Responsibility")}:</strong> {kr.Responsibility ?? "-"}</span>");
                            sb.AppendLine("</div>");

                            // Progress bar with flexbox
                            sb.AppendLine("<div class='progress-container'>");
                            sb.AppendLine($"<div class='progress-bar'><div class='progress-fill {progressColor}' style='width:{kr.Progress}%;'></div></div>");
                            sb.AppendLine($"<span class='progress-text'>{kr.Progress}%</span>");
                            sb.AppendLine("</div>");

                            sb.AppendLine("</div>");
                            sb.AppendLine("</div>");
                            sb.AppendLine("</div>");
                            krIndex++;
                        }

                        sb.AppendLine("</div></div>");
                    }

                    sb.AppendLine("</div></div>");
                    index++;
                }
            }
            else
            {
                sb.AppendLine($"<div class='no-data'>{L("NoObjectivesFound")}</div>");
            }

            sb.AppendLine("</body></html>");
            return sb.ToString();
        }

        private string FormatValueWithMetric(string value, string metric)
        {
            if (string.IsNullOrEmpty(value)) return "-";
            if (string.IsNullOrEmpty(metric)) return value;

            var prefixSymbols = new[] { "$", "€", "£", "¥" };
            if (prefixSymbols.Contains(metric)) return $"{metric} {value}";
            if (metric == "%") return $"{value}%";
            return $"{value} {metric}";
        }

        private string GetProgressColor(int progress, DateTime? toDate)
        {
            if (progress >= 100) return "progress-green";
            if (toDate.HasValue && toDate.Value < DateTime.Now) return "progress-red";
            if (progress < 30) return "progress-yellow";
            return "progress-blue";
        }

        private (int Total, int Completed, int OnTrack, int AtRisk, int Overdue) CalculateStats(List<ObjectiveReportItem> objectives)
        {
            int total = 0, completed = 0, onTrack = 0, atRisk = 0, overdue = 0;
            var now = DateTime.Now;

            foreach (var obj in objectives)
            {
                total++;
                if (obj.Progress >= 100) completed++;
                else if (obj.ToDate.HasValue && obj.ToDate.Value < now) overdue++;
                else if (obj.Progress > 0) onTrack++;
                else atRisk++;

                if (obj.KeyResults != null)
                {
                    foreach (var kr in obj.KeyResults)
                    {
                        total++;
                        if (kr.Progress >= 100) completed++;
                        else if (kr.ToDate.HasValue && kr.ToDate.Value < now) overdue++;
                        else if (kr.Progress > 0) onTrack++;
                        else atRisk++;
                    }
                }
            }

            return (total, completed, onTrack, atRisk, overdue);
        }

        private string FormatPeriod(DateTime? fromDate, DateTime? toDate)
        {
            if (!fromDate.HasValue && !toDate.HasValue) return "-";
            var from = fromDate?.ToString("MMM yyyy") ?? "";
            var to = toDate?.ToString("MMM yyyy") ?? "";
            return from + (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to) ? "" : " - ") + to;
        }

        /// <summary>
        /// Generate PDF from HTML using Syncfusion HtmlConverter with Blink (Chromium) rendering engine.
        /// This properly supports modern CSS including flexbox.
        /// </summary>
        private async Task<byte[]> GeneratePdfFromHtml(string htmlContent, string logoDataUrl, string companyName, string reportTitle, string generatedOnText, string filterText)
        {
            // Get localized strings before Task.Run (threading safety)
            var pageText = L("Page");
            var ofText = L("Of");
            var dateText = $"{generatedOnText}: {DateTime.Now:dd-MMM-yyyy}";

            return await Task.Run(() =>
            {
                var htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.Blink);

                var blinkConverterSettings = new BlinkConverterSettings
                {
                    Margin = new Syncfusion.Pdf.Graphics.PdfMargins
                    {
                        Top = 25,  // Minimal space - header starts near page edge
                        Bottom = 35,
                        Left = 15,
                        Right = 15
                    },
                    PdfPageSize = PdfPageSize.A4,
                    EnableJavaScript = true,
                    ViewPortSize = new Syncfusion.Drawing.Size(1024, 0)
                };

                // Create compact header template (repeats on all pages)
                var headerTemplate = new PdfPageTemplateElement(new Syncfusion.Drawing.RectangleF(0, 0, 565, 45));
                var titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
                var dateFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8);
                var filterFont = new PdfStandardFont(PdfFontFamily.Helvetica, 7);
                var navyBrush = new PdfSolidBrush(new PdfColor(0, 0, 128));
                var grayBrush = new PdfSolidBrush(new PdfColor(102, 102, 102));
                var linePen = new PdfPen(new PdfColor(0, 0, 128), 1.5f);

                // Draw logo if available
                if (!string.IsNullOrEmpty(logoDataUrl) && logoDataUrl.StartsWith("data:image"))
                {
                    try
                    {
                        var base64Data = logoDataUrl.Substring(logoDataUrl.IndexOf(",") + 1);
                        var imageBytes = Convert.FromBase64String(base64Data);
                        using (var ms = new MemoryStream(imageBytes))
                        {
                            var logoImage = new PdfBitmap(ms);
                            // Scale logo to fit (max height 30, max width 100)
                            float scale = Math.Min(100f / logoImage.Width, 30f / logoImage.Height);
                            float logoWidth = logoImage.Width * scale;
                            float logoHeight = logoImage.Height * scale;
                            headerTemplate.Graphics.DrawImage(logoImage, new Syncfusion.Drawing.RectangleF(0, 2, logoWidth, logoHeight));
                        }
                    }
                    catch { /* Ignore logo errors */ }
                }
                else if (!string.IsNullOrEmpty(companyName))
                {
                    // Draw company name if no logo
                    var companyFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Bold);
                    headerTemplate.Graphics.DrawString(companyName, companyFont, navyBrush, new Syncfusion.Drawing.PointF(0, 10));
                }

                // Draw title on right
                var titleSize = titleFont.MeasureString(reportTitle);
                headerTemplate.Graphics.DrawString(reportTitle, titleFont, navyBrush, new Syncfusion.Drawing.PointF(565 - titleSize.Width, 5));

                // Draw date below title
                var dateSize = dateFont.MeasureString(dateText);
                headerTemplate.Graphics.DrawString(dateText, dateFont, grayBrush, new Syncfusion.Drawing.PointF(565 - dateSize.Width, 20));

                // Draw filter if provided (on same line as date if short, otherwise below)
                if (!string.IsNullOrEmpty(filterText))
                {
                    var filterSize = filterFont.MeasureString(filterText);
                    headerTemplate.Graphics.DrawString(filterText, filterFont, grayBrush, new Syncfusion.Drawing.PointF(565 - filterSize.Width, 30));
                }

                // Draw header line
                headerTemplate.Graphics.DrawLine(linePen, 0, 40, 565, 40);

                blinkConverterSettings.PdfHeader = headerTemplate;

                // Create footer template with page numbers
                var footerTemplate = new PdfPageTemplateElement(new Syncfusion.Drawing.RectangleF(0, 0, 565, 30));
                var footerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 9);
                var footerBrush = new PdfSolidBrush(new PdfColor(102, 102, 102));
                var footerLinePen = new PdfPen(new PdfColor(200, 200, 200), 1);

                // Draw footer line
                footerTemplate.Graphics.DrawLine(footerLinePen, 0, 0, 565, 0);

                // Draw report title on left
                footerTemplate.Graphics.DrawString(reportTitle, footerFont, footerBrush, new Syncfusion.Drawing.PointF(0, 8));

                // Draw page numbers on right using automatic fields
                var pageNumberField = new PdfPageNumberField(footerFont, footerBrush);
                var pageCountField = new PdfPageCountField(footerFont, footerBrush);
                var compositeField = new PdfCompositeField(footerFont, footerBrush, pageText + " {0} " + ofText + " {1}", pageNumberField, pageCountField);
                compositeField.Draw(footerTemplate.Graphics, new Syncfusion.Drawing.PointF(480, 8));

                blinkConverterSettings.PdfFooter = footerTemplate;

                htmlConverter.ConverterSettings = blinkConverterSettings;

                using (var pdfDocument = htmlConverter.Convert(htmlContent, ""))
                {
                    using (var outputStream = new MemoryStream())
                    {
                        pdfDocument.Save(outputStream);
                        return outputStream.ToArray();
                    }
                }
            });
        }

        private string GetProgressClass(int progress, DateTime? toDate)
        {
            if (progress >= 100) return "completed";
            if (toDate.HasValue && toDate.Value < DateTime.Now) return "overdue";
            if (progress < 30) return "at-risk";
            return "";
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? type)
        {
            GetObjectiveForEditOutput getObjectiveForEditOutput;
            List<ObjectiveUserLookupTableDto> ObjectiveUserList = null;
            List<int> CorporateObjective = null;
            WeekdayDto[] WeekDays = null;

            ViewBag.data = _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == id && c.LinkedObjectiveType == 1).Select(c => c.LinkedObjectiveId).ToList();

            if (id.HasValue)
            {
                getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int)id });
                //ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdownByDepartment(getObjectiveForEditOutput.Objective.OrganizationUnitId.Value);
                //task = ObjectMapper.Map<List<CreateOrEditKeyResultDto>>(from m in _agendaTaskRepository.GetAll()
                //														 where m.MasterRecordId == id
                //														 select m).ToList();
                //CorporateObjective = (from m in _linkedCorporateObjectiveRepository.GetAll()
                //					  where m.ObjectiveId == id
                //					  select m.Id).ToList();
            }
            else
            {
                getObjectiveForEditOutput = new GetObjectiveForEditOutput
                {
                    Objective = new CreateOrEditObjectiveDto(),
                    WorkingDays = WeekDays

                };
                ObjectiveUserList = await _objectivesAppService.GetAllUserForTableDropdown();
                getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
                getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;
                getObjectiveForEditOutput.Objective.Type = type;

            }


            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                Objective = getObjectiveForEditOutput.Objective,
                ObjectiveLevelLevelName = getObjectiveForEditOutput.ObjectiveLevelLevelName,
                OrganizationUnitDisplayName = getObjectiveForEditOutput.OrganizationUnitDisplayName,
                UserName = getObjectiveForEditOutput.UserName,
                WorkingDays = getObjectiveForEditOutput.WorkingDays,
                TblTeamTeamName = getObjectiveForEditOutput.TblTeamTeamName,
                ObjectiveObjectiveLevelList = await _objectivesAppService.GetAllObjectiveLevelForTableDropdown(type),
                ObjectiveProjectList = await _objectivesAppService.GetAllProjectForTableDropdown(),

                ObjectiveOrganizationUnitList = await _objectivesAppService.GetAllOrganizationUnitForTableDropdown(),
                StrategyList = (type == 4 ? null : await _objectivesAppService.GetAllStrategyList()),
                SpaceList = (type == 4 ? null : await _objectivesAppService.GetAllSpaceForTableDropdown()),
                ObjectiveUserList = await _objectivesAppService.UserListWithDepartment(),// await _objectivesAppService.GetAllUserForTableDropdown(),
                ObjectiveTblTeamList = await _objectivesAppService.GetAllTblTeamForTableDropdown(),
                CorporateObjectiveList = await _objectivesAppService.GetAllCorporateObjectiveForTableDropdown(),
                LinkedCorporateObjective = CorporateObjective

            };

            return PartialView("CreateOrEditModal", viewModel);
        }

        public async Task<ViewComponentResult> ObjectiveCommunication(int? MasterRecordId, int? ModuleId)
        {

            return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = ModuleId });


        }

        [AbpMvcAuthorize(AppPermissions.Pages_Objectives_Create, AppPermissions.Pages_Objectives_Edit)]
        public async Task<PartialViewResult> AddStrategy(int? id)
        {
            GetObjectiveForEditOutput getObjectiveForEditOutput;


            if (id.HasValue)
            {
                getObjectiveForEditOutput = await _objectivesAppService.GetObjectiveForEdit(new EntityDto { Id = (int)id });
                ViewBag.data = _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == id && c.LinkedObjectiveType == 1).Select(c => c.LinkedObjectiveId).ToList();


            }
            else
            {
                getObjectiveForEditOutput = new GetObjectiveForEditOutput
                {
                    Objective = new CreateOrEditObjectiveDto()
                };
                //  getObjectiveForEditOutput.Objective.FromDate = DateTime.Now;
                //  getObjectiveForEditOutput.Objective.ToDate = DateTime.Now;

            }


            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                Objective = getObjectiveForEditOutput.Objective,

            };

            return PartialView("AddStrategy", viewModel);
        }

        public async Task<PartialViewResult> AddStrategyObjective(int? Id)
        {
            var model = new ObjectiveViewModel
            {
                Objectives = await _objectivesAppService.GetAllPerspective((int?)GRC.Status.ModuleStatusNames.ObjectiveType.Perspective, Id),
            };

            return PartialView("_AddStrategyObjective", model);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateSpaceDLL()
        {

            var Spaces = await _objectivesAppService.GetAllSpaceForTableDropdown();


            return Json(Spaces);
        }


        [HttpPost]
        public async Task<PartialViewResult> GetKR(int? id, int? creatorId)
        {
            var KR = await _objectivesAppService.GetAllKeyResults(id);

            var TodoList = new CreateOrEditTodolistViewModel()
            {
                Todolist = new CreateOrEditTodolistDto(),
                TodolistUserList = await _todolistsAppService.UserListWithDepartment(),
            };
            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                Objective = new CreateOrEditObjectiveDto { Id = id },
                MasterRecordId = id,
                CreatorId = creatorId,
                KeyResult = KR
            };
            ViewBag.data = _linkedObjectiveRepository.GetAll().Where(c => c.ObjectiveId == id && c.LinkedObjectiveType == 1).Select(c => c.LinkedObjectiveId).ToList();

            return PartialView("_GetKR", viewModel);
        }


        public async Task GetSuggestions(string Activityname)
        {
            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");

            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            var tenant = _tenantManager.GetById(AbpSession.TenantId.Value);

            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";
            //ChatMessage[] messages =
            //[
            //    new SystemChatMessage("You are a helpful assistant that helps describe images."),
            //    new UserChatMessage(imagePart, ChatMessageContentPart.CreateTextMessageContentPart("describe this image"))
            //];

            //ChatCompletionOptions options = new ChatCompletionOptions()
            //{
            //    MaxTokens= 2048,
            //    // Other properties can be set here as needed
            //};

            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(
              // System messages represent instructions or other guidance about how the assistant should behave
              //new SystemChatMessage("You are a helpful assistant that talks like a pirate."),
              //// User messages represent user input, whether historical or the most recen tinput
              //new UserChatMessage("Hi, can you help me?"),
              //// Assistant messages in a request represent conversation history for responses
              //new AssistantChatMessage("Arrr! Of course, me hearty! What can I do for ye?"),
              new UserChatMessage("List 3-4 concise strategic goals for " + Activityname + "  over the next  " + 5 + " year, horizon, aligned with our mission " + tenant.Mission + ". Begin each goal with a number (1., 2., etc.) and limit each to a maximum of two sentences without including additional explanations.")
          );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {

                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();


                        }


                    }
                    //Console.Write(contentPart.Text);
                }
            }



        }


        [HttpPost]
        public async Task<PartialViewResult> GetReport(CreateOrEditObjectiveDto obj)
        {


            return PartialView("_ObjReport", obj);
        }


        [HttpPost]
        public async Task<PartialViewResult> GetComments(ApplicationCommentsDto input)
        {
            input.ModuleId = 2;
            var UserComment = await _applicationCommentsesAppService.GetAllComments(input);

            return PartialView("_GetComments", UserComment);
        }
        [HttpPost]
        public async Task<ViewComponentResult> KeyResultsVC(int? id)
        {


            return ViewComponent("KeyResults", new { MasterRecordId = id });
        }

        public async Task<PartialViewResult> GetActionPlanModal(int? MasterId)
        {
            ViewBag.MasterId = MasterId;

            return PartialView("_GetActionPlanModal");
        }
        public async Task GetActionPlan(string Task)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";
            //ChatMessage[] messages =


            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(
              //                new UserChatMessage(@"Please generate an action plan list for: " + Task + @". 
              //Requirements:
              //- Exactly 8 steps
              //- Titles only (no descriptions)
              //")
              new UserChatMessage("Create an action plan list of 8 (Titles only no description) for the following task " + Task + ".")
          );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {

                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();


                        }


                    }
                }
            }


        }


        public async Task GetObjective(string Strategy)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";
            //ChatMessage[] messages =


            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(

              new UserChatMessage("Create objective list of 4 (titles only ) for the following Strategic goal " + Strategy + ".")
          );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {

                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();


                        }


                    }
                }
            }


        }


        public async Task<PartialViewResult> GetKeyResultModal(int? MasterId)
        {
            ViewBag.MasterId = MasterId;

            return PartialView("_GetKeyResultModal");
        }
        public async Task GetKeyResults(string obj)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");
            string FinishReason = "stop";
            //ChatMessage[] messages =


            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(

              new UserChatMessage("Suggest 4 key results without number and asterisks for the following objective: " + obj)
          );

            foreach (StreamingChatCompletionUpdate completionUpdate in completionUpdates)
            {
                if (completionUpdate.FinishReason == ChatFinishReason.Stop || completionUpdate.FinishReason == ChatFinishReason.Length)
                {
                    await response.WriteAsync($"data: {FinishReason}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();

                }
                else
                {
                    foreach (ChatMessageContentPart contentPart in completionUpdate.ContentUpdate)
                    {

                        if (!string.IsNullOrWhiteSpace(contentPart.Text))
                        {
                            await response.WriteAsync($"data: {contentPart.Text}\n\n");
                            await response.Body.FlushAsync();


                        }


                    }
                }
            }


        }



      //  [HttpPost]
        //public async Task<ActionResult> UploadFile(IFormCollection form)
        //{

        //    var Id = Convert.ToInt32(form["id"]);
         
        //    var AutoCode = form["autoCode"];


        //    int projectId;
           
          

        //    if (Request.Form.Files.Count > 0)
        //    {
        //        foreach (var itm in Request.Form.Files)
        //        {
        //            ProjectFile Pf = new ProjectFile();
        //            var file = itm;

        //            //Check input
        //            if (file == null)
        //            {
        //                throw new UserFriendlyException(L("File_Empty_Error"));
        //            }

        //            if (file.Length > 10000000) //10MB
        //            {
        //                throw new UserFriendlyException(L("File_SizeLimit_Error"));
        //            }

        //            var URL = await _objectivesAppService.UploadDocument(file, "Objective/" + AutoCode);

        //            Pf.FileExtension = Path.GetExtension(file.FileName);
        //            Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
        //            Pf.ContentType = file.ContentType;
        //            Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
        //            Pf.DocumentName = Path.GetFileNameWithoutExtension(file.FileName);
        //            Pf.FileSize = file.Length;
        //            Pf.RecordId = (int)Id; //subfolders.FirstOrDefault().Project.Id;
        //            //Pf.DocumentTemplateType = obj.DocumentTemplateType;
        //            //Pf.OrganizationUnitId = obj.OrganizationUnitId;
        //            //Pf.DocumentCategoryId = obj.DocumentCategoryId;
        //            //Pf.DocumentTypeId = obj.DocumentTypeId;
        //            Pf.ProjectId = projectId;
        //            Pf.OldProjectId = projectId;
        //            Pf.Hierarchy = "Objectve";
        //            Pf.ActiveFile = true;
        //            Pf.CurrentFile = false;
        //            Pf.RetentionType = 1;
        //            Pf.ResolutionStatus = 4;
        //            //    Pf.DocumentNo = obj.DocumentNo;
        //            //  Pf.Version = "1";
        //            Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.KeyResult;
        //            if (_session.TenantId != null)
        //            {
        //                Pf.TenantId = (int?)_session.TenantId;
        //            }
        //            await _projectFileRepository.InsertAsync(Pf);
        //            await CurrentUnitOfWork.SaveChangesAsync();
                   
        //        }
        //    }


        //    return Json(true);
        //}
    



        public ActionResult GetAttachments(string autoCode, string name)
        {
            //var data = (from caf in _incidentFileRepository.GetAll()
            //            where caf.IncidentId == id
            //            select caf).ToList();
            //Get the images list from repository
            var attachmentsList = new List<AttachmentsModel>();
            //foreach (var itm in data)
            //{
            //    attachmentsList.Add(new AttachmentsModel
            //    {
            //        AttachmentID = itm.Id,
            //        FileName = itm.FileName,
            //        FileSize = itm.FileSize,
            //        FileExtention = itm.FileExtension,
            //        FilePath = itm.FilePath,
            //        Status = itm.Status
            //    });

            //}



            return Json(attachmentsList);
        }

        public async Task<PartialViewResult> UploadFiles(int id, string autoCode)
        {
            ViewBag.id = id;
           
            ViewBag.autoCode = autoCode;
            return PartialView("_UploadFiles");
        }
        //public async Task<PartialViewResult> UploadFile(int id)
        //{
        //    ViewBag.Id = id;

        //    return PartialView("_UploadFile");
        //}

        public async Task<PartialViewResult> FileExplorer(int id)
        {
            var Files = await _objectivesAppService.GetObjectiveFiles(id);


            return PartialView("_FileExplorer", Files);

        }

        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }



        [HttpPost]
        public async Task<ViewComponentResult> GetTeamPic(int? id)
        {


            return ViewComponent("ObjectiveTeamListing", new { id = id });
        }
        [HttpPost]
        public async Task<PartialViewResult> LinkedObjectiveModal()
        {


            return PartialView("_LinkedObjectiveModal");
        }
        [HttpPost]
        public async Task<PartialViewResult> UNLinkedObjectiveModal()
        {


            return PartialView("_UNLinkedObjectiveModal");
        }
        [HttpPost]
        public async Task<ViewComponentResult> UNLinkedObjectives(int?[] ObjectiveId)
        {


            return ViewComponent("UNLinkedObjective", new { ObjectiveId = ObjectiveId });
        }
        [HttpPost]
        public async Task<PartialViewResult> UNLinkedObjective(int?[] ObjectiveId)
        {
            ViewBag.data = ObjectiveId;

            return PartialView("UNLinkedObjective");
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetKeyResult(string data)
        {

            return ViewComponent("ObjectiveListing", new { data = data });
        }


        [HttpPost]
        public async Task<ViewComponentResult> LinkedObjective(int?[] ObjectiveId, bool IsList, bool IsSelected)
        {


            return ViewComponent("LinkedObjective", new { ObjectiveId = ObjectiveId, IsList = IsList, IsSelected = IsSelected });
        }
        [HttpPost]
        public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId, int? ModuleId)
        {

            return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = ModuleId });
        }
        [HttpPost]
        public async Task<ViewComponentResult> UpdateTodoVC(int? TaskId, int ModuleId)
        {

            return ViewComponent("AppTodo", new { TaskId = TaskId, ModuleId = ModuleId });
        }

        //[HttpPost]
        //public async Task<ActionResult> ByObjectiveDepartmentCount()
        //{
        //	IEnumerable<dynamic> DMCategoryByDepartmentChart = await _documentManagementsAppService.DMCategoryByDepartmentChart();

        //	if (DMCategoryByDepartmentChart.Count() != 0)
        //	{

        //		ViewBag.DMCategoryByDepartmentChart = JsonConvert.SerializeObject(ChartData(DMCategoryByDepartmentChart));
        //	}
        //	return PartialView("_DMCategoryByDepartmentChart");
        //}


        [HttpPost]
        public async Task<ActionResult> ByObjectiveLevelCount()
        {
            IEnumerable<dynamic> ByObjectiveLevelCount = await _objectivesAppService.ByObjectiveLevelCount();

            if (ByObjectiveLevelCount.Count() != 0)
            {

                ViewBag.ByObjectiveLevelCount = JsonConvert.SerializeObject(ChartData(ByObjectiveLevelCount));
            }
            return PartialView("_ByObjectiveLevelCount");
        }

        [HttpPost]
        public async Task<ActionResult> ByObjectiveDepartmentCount()
        {
            IEnumerable<dynamic> ByObjectiveDepartmentCount = await _objectivesAppService.ByObjectiveDepartmentCount();

            if (ByObjectiveDepartmentCount.Count() != 0)
            {

                ViewBag.ByObjectiveDepartmentCount = JsonConvert.SerializeObject(ChartData(ByObjectiveDepartmentCount));
            }
            return PartialView("_ByObjectiveDepartmentCount");
        }
        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC()
        {

            return ViewComponent("ObjectiveStats");
        }

        public async Task<PartialViewResult> ViewObjective(int id)
        {
            var model = new ObjectiveDto { Id = id };

            return PartialView("ViewObjective", model);
        }
        //[HttpPost]
        //public async Task<ActionResult> GetTree(int LevelId,string timeline)
        //{
        //	var getObjectiveForViewDto = await _objectivesAppService.GetObjective();
        //	var model = new ObjectiveViewModel()
        //	{
        //		Objectives = getObjectiveForViewDto.Objectives

        //	};
        //	return PartialView("_GetTree", model);
        //}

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

        //[HttpPost]
        //public async Task<PartialViewResult> GetKR(int id)
        //{
        //	AgendaCommentsDto agendaComments = new AgendaCommentsDto();
        //	agendaComments.Agenda = ObjectMapper.Map<List<AgendaTaskDto>>(from o in await _agendaTaskRepository.GetAllListAsync()
        //																  where o.MasterRecordId == id && o.ModuleId == 2
        //																  select o).ToList();
        //	agendaComments.Comments = ObjectMapper.Map<List<GetApplicationCommentsForViewDto>>(await _applicationCommentsesAppService.GetAllComments(id, 2));

        //	return PartialView("_GetKR", agendaComments);
        //}
        //Excutation Plan
        //public async Task<IActionResult> Report()
        //{

        //    var report = new StrategyReport();
        //    report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
        //    report.Parameters["UserId"].Value = AbpSession.UserId ?? 0;

        //    return View(report);
        //}
        //  Standalone Objective
        //public async Task<IActionResult> Report1()
        //{

        //    var report = new ObjectiveReport();
        //    report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
        //    report.Parameters["UserId"].Value = AbpSession.UserId ?? 0;

        //    return View(report);
        //}

        [HttpPost]
        public async Task<ActionResult> GetObjectiveTree(int id)
        {
           
            var treeData = await _objectivesAppService.GetObjectiveTree(id);
            var rootNodes = BuildObjectiveTree(treeData, id);

            // Convert to ApexCharts format for dependency diagram
            var apexSeries = ConvertToApexSeries(rootNodes);

            return Json(apexSeries);
        }

        private List<ObjectiveDto> BuildObjectiveTree(List<ObjectiveDto> flatNodes, int requestedObjectiveId)
        {
            if (flatNodes == null || !flatNodes.Any())
                return new List<ObjectiveDto>();

            // Step 1: Find the specific objective we requested (regardless of ParentId)
            var mainObjective = flatNodes.FirstOrDefault(node => node.Id == requestedObjectiveId);

            if (mainObjective == null)
                return new List<ObjectiveDto>();

            // Step 2: Find KeyResults (from Objectives table where ParentId = RequestedObjectiveId)
            var keyResults = flatNodes.Where(node => node.ParentId == requestedObjectiveId).ToList();

            // Step 3: For each KeyResult, find its Tasks and build task hierarchy recursively
            foreach (var keyResult in keyResults)
            {
                var tasks = flatNodes.Where(node => node.ParentId == keyResult.Id).ToList();

                // Step 3a: For each task, recursively find its sub-tasks
                BuildTaskHierarchy(tasks, flatNodes);

                keyResult.Children = tasks.Any() ? tasks : new List<ObjectiveDto>();
            }

            // Step 4: Assign KeyResults as children of the main objective
            mainObjective.Children = keyResults.Any() ? keyResults : new List<ObjectiveDto>();

            return new List<ObjectiveDto> { mainObjective };
        }

        private void BuildTaskHierarchy(List<ObjectiveDto> tasks, List<ObjectiveDto> allNodes)
        {
            foreach (var task in tasks)
            {
                // Find sub-tasks for this task (from Todolists where ParentId = TaskId)
                var subTasks = allNodes.Where(node => node.ParentId == task.Id).ToList();

                if (subTasks.Any())
                {
                    // Recursively build hierarchy for sub-tasks
                    BuildTaskHierarchy(subTasks, allNodes);
                    task.Children = subTasks;
                }
                else
                {
                    task.Children = new List<ObjectiveDto>();
                }
            }
        }

        private List<object> ConvertToApexSeries(List<ObjectiveDto> nodes)
        {
            var series = new List<object>();

            foreach (var node in nodes)
            {
                series.Add(new
                {
                    id = node.Id,
                    data = new
                    {
                        title = node.Title,
                        description = node.Description,
                        progress = node.Progress ?? 0,
                        assignedTo = node.AssignedToName,
                        assignedToUserId = node.AssignedTo,
                        startValue = node.StartValue,
                        targetValue = node.TargetValue,
                        dueDate = node.DueDate?.ToString("yyyy-MM-dd"),
                        status = node.Status
                    },
                    children = node.Children?.Any() == true ? ConvertToApexSeries(node.Children) : new List<object>()
                });
            }

            return series;
        }

        //public async Task<IActionResult> Report()
        //{
        //    var report = new ObjectiveReport();
        //    int tenantId = 0;
        //    long userId = 0;
        //    tenantId = (int)_abpSession.TenantId;
        //    userId = (long)_abpSession.UserId;

        //    report.Parameters["TenantId"].Value = tenantId;
        //    report.Parameters["UserId"].Value = userId;
        //    report.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

        //    // Get objectives for dropdown
        //    var allObjectives = await _objectivesAppService.GetAllObjective();
        //  //  report.Tag = new { TenantId = tenantId, UserId = userId };
        //    // Configure the parameter with lookup settings
        //    var objParam = report.Parameters["objDescriptionId"];
        //    if (objParam != null)
        //    {
        //        objParam.LookUpSettings = new DynamicListLookUpSettings
        //        {
        //            DataSource = allObjectives,
        //            DisplayMember = "Description",
        //            ValueMember = "Id"
        //        };
        //        objParam.Visible = true; // Ensure parameter is visible
        //        objParam.MultiValue = true; // Ensure single selection
        //        objParam.Type = typeof(string);
        //        objParam.Description = "Select Objective"; // Optional: Friendly name
        //        // Set default value if available
        //        if (allObjectives.Any())
        //        {
        //            //  objParam.Value = allObjectives.First().Id;
        //           // objParam.Value = allObjectives.Take(1).Select(x => x.Id).ToArray();
        //            objParam.Value = allObjectives.Take(1).Select(x => x.Id.ToString()).ToArray();
        //        }
        //    }
        //    report.RequestParameters = true;

        //    // Handle parameter submission
        //    report.ParametersRequestSubmit += async (s, e) =>
        //    {
        //        int tenantId = 0;
        //        long userId = 0;
        //        tenantId = (int)_abpSession.TenantId;
        //        userId = (long)_abpSession.UserId;

        //        report.Parameters["TenantId"].Value = tenantId;
        //        report.Parameters["UserId"].Value = userId;
        //        UpdateReportData(s as ObjectiveReport, e);
        //    };
        //    report.DataSourceDemanded +=  (s, e) =>
        //    {
        //        int tenantId = 0;
        //        long userId = 0;
        //        tenantId = (int)_abpSession.TenantId;
        //        userId = (long)_abpSession.UserId;

        //        report.Parameters["TenantId"].Value = tenantId;
        //        report.Parameters["UserId"].Value = userId;
        //        UpdateReportData(s as ObjectiveReport, null);
        //    };
        //    // Handle initial load
        //    if (!string.IsNullOrWhiteSpace(objParam?.Value?.ToString()))
        //    {
        //        UpdateReportData(report, null);
        //    }



        //    var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
        //    var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
        //    var uiCulture = requestCulture?.RequestCulture.UICulture.Name;

        //    if (uiCulture == "ar")
        //    {
        //        report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
        //        Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
        //        Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
        //        report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
        //        var toc = report.Bands.SelectMany(b => b.Controls.OfType<XRTableOfContents>()).FirstOrDefault();
        //        toc.LevelTitle.Text = "فهرس المحتويات";
        //        toc.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
        //        if (pageInfo != null)
        //        {
        //            pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;                    
        //            pageInfo.BeforePrint += (sender, e) =>
        //            {
        //                var info = sender as XRPageInfo;
        //                if (info != null)
        //                {
        //                    string ConvertToArabicDigits(string input)
        //                    {
        //                        return input.Replace('0', '٠')
        //                                    .Replace('1', '١')
        //                                    .Replace('2', '٢')
        //                                    .Replace('3', '٣')
        //                                    .Replace('4', '٤')
        //                                    .Replace('5', '٥')
        //                                    .Replace('6', '٦')
        //                                    .Replace('7', '٧')
        //                                    .Replace('8', '٨')
        //                                    .Replace('9', '٩');
        //                    }
        //                    info.Text = ConvertToArabicDigits(info.Text);
        //                }
        //            };
        //        }
        //        return View(report);
        //    }
        //    return View(report);
        //}

        //private void UpdateReportData(ObjectiveReport report, ParametersRequestEventArgs e)
        //{
        //    int selectedId = 0;

        //    if (e != null)
        //    {
        //        var parameter = e.ParametersInformation
        //            .FirstOrDefault(p => p.Parameter.Name == "objDescriptionId");

        //        if (parameter != null)
        //            selectedId = Convert.ToInt32(parameter.Parameter.Value);
        //    }
        //    else if (report.Parameters["objDescriptionId"]?.Value != null)
        //    {
        //        selectedId = Convert.ToInt32(report.Parameters["objDescriptionId"].Value);
        //    }

        //    if (selectedId <= 0)
        //        return;

        //    ObjectiveDto objective =
        //        _objectivesAppService.GetObjectiveTree1(selectedId)
        //            .GetAwaiter().GetResult();

        //    // Main report datasource
        //    report.DataSource = new List<ObjectiveDto> { objective };

        //    var subreportControl = report.FindControl("xrSubreport1", true) as XRSubreport;
        //    if (subreportControl == null)
        //        return;

        //    var subReport = new ObjectiveKeyResultSubReport();

        //    subReport.Parameters["objId"].Value = selectedId;
        //    subReport.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
        //    subReport.RequestParameters = false;
        //    subReport.DataSource = new List<ObjectiveDto> { objective };

        //    // 🔴 CRITICAL: Apply RTL & Culture explicitly to subreport
        //    var culture = Thread.CurrentThread.CurrentUICulture;

        //    if (culture.TwoLetterISOLanguageName == "ar")
        //    {
        //        subReport.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        subReport.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;

        //        Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
        //        Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");

        //        subReport.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
        //        subReport.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

        //        // Apply RTL to all controls inside subreport
        //        foreach (var table in subReport.Bands
        //                     .SelectMany(b => b.Controls.OfType<XRTable>()))
        //        {
        //            table.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        }

        //        foreach (var panel in subReport.Bands
        //                     .SelectMany(b => b.Controls.OfType<XRPanel>()))
        //        {
        //            panel.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
        //        }

        //        foreach (var cell in subReport.Bands
        //                     .SelectMany(b => b.Controls.OfType<XRTableCell>()))
        //        {
        //            cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        //        }
        //    }

        //    subreportControl.ReportSource = subReport;
        //}

        public async Task<IActionResult> Report()
        {
            var report = new ObjectiveReport();

            // Capture current session context
            var tenantId = _abpSession.TenantId ?? 0;
            var userId = _abpSession.UserId ?? 0L;

            // Store context in report tag for callbacks
            report.Tag = new ReportContext
            {
                TenantId = tenantId,
                UserId = userId
            };

            // Set report parameters
            report.Parameters["TenantId"].Value = tenantId;
            report.Parameters["UserId"].Value = userId;
            report.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

            // Get objectives for dropdown (uses controller's UoW)
            var allObjectives = await _objectivesAppService.GetAllObjective();

            // Configure multi-select parameter
            var objParam = report.Parameters["objDescriptionId"];
            if (objParam != null)
            {
                objParam.Value = null;
                objParam.LookUpSettings = new DynamicListLookUpSettings
                {
                    DataSource = allObjectives,
                    DisplayMember = "Description",
                    ValueMember = "Id"
                };
                objParam.Visible = true;
                objParam.MultiValue = true;
                objParam.Type = typeof(string);
                objParam.Description = "Select Objective";
                // Set default selection
                objParam.AllowNull = true;
                
                //if (allObjectives.Any())
                //{
                //    objParam.Value = allObjectives.Take(1).Select(x => x.Id.ToString()).ToArray();
                //}
            }

            report.RequestParameters = true;

            // Synchronous event handlers (DevExpress requirement)
            report.ParametersRequestSubmit += Report_ParametersRequestSubmit;
            report.DataSourceDemanded += Report_DataSourceDemanded;

            var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
            var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
            var uiCulture = requestCulture?.RequestCulture.UICulture.Name;
           

            if (uiCulture == "ar")
            {
                report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
                var toc = report.Bands.SelectMany(b => b.Controls.OfType<XRTableOfContents>()).FirstOrDefault();
                toc.LevelTitle.Text = "فهرس المحتويات";
                toc.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;

                var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
                if (pageInfo != null)
                {
                    pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                    pageInfo.BeforePrint += PageInfo_BeforePrint;
                }
                return View(report);
            }
         
            // var panel = report.Bands.SelectMany(b => b.Controls.OfType<DevExpress.XtraReports.UI.XRPanel>())
            //    .FirstOrDefault(x => x.Name == "xrPanel3");
            //if (panel != null)
            //{
            //    // Set basic XRPanel properties (uniform width applies to all borders)
            //    panel.Borders = DevExpress.XtraPrinting.BorderSide.Top;
            //    panel.BorderColor = Color.Black;  
            //    panel.BorderWidth = 1f;
            //    panel.Borders = DevExpress.XtraPrinting.BorderSide.Bottom;
            //    panel.BorderColor = Color.Black;
            //    panel.BorderWidth = 1f;
            //    panel.Borders = DevExpress.XtraPrinting.BorderSide.Right;
            //    panel.BorderColor = Color.Black;
            //    panel.BorderWidth = 1f;
            //    panel.Borders = DevExpress.XtraPrinting.BorderSide.Left; // Example left position
            //    panel.BorderColor = Color.DarkBlue;  
            //    panel.BorderWidth = 3f;
            //    panel.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            //}

            return View(report);
        }

        private void Report_ParametersRequestSubmit(object sender, ParametersRequestEventArgs e)
        {
            LoadReportData(sender as ObjectiveReport, e);
        }

        private void Report_DataSourceDemanded(object sender, EventArgs e)
        {
            LoadReportData(sender as ObjectiveReport, null);
        }

        private void LoadReportData(ObjectiveReport report, ParametersRequestEventArgs e)
        {
            if (report?.Tag == null) return;

            var context = (ReportContext)report.Tag;

            // Extract selected objective IDs from parameter
            List<int> selectedIds = ReadMultiValueIds(
                e?.ParametersInformation?
                    .FirstOrDefault(p => p.Parameter.Name == "objDescriptionId")?.Parameter.Value
                ?? report.Parameters["objDescriptionId"]?.Value);

            if (!selectedIds.Any()) return;

            try
            {
                // **CRITICAL**: Use ABP's Use() method for session context
                using (_abpSession.Use(context.TenantId, context.UserId))
                {
                    var objectives = new List<ObjectiveDto>();

                    // Load selected objectives
                    foreach (var id in selectedIds)
                    {
                        try
                        {
                            var obj = _objectivesAppService.GetObjectiveTree1(id).GetAwaiter().GetResult();
                            if (obj != null)
                            {
                                objectives.Add(obj);
                            }
                        }
                        catch (Exception ex)
                        {
                          //  Logger.LogWarning(ex, $"Failed to load objective {id}");
                        }
                    }

                    // Set main report data
                    report.DataSource = objectives;
                    ApplyCustomPanelBorder(report);

                }
            }
            catch (Exception ex)
            {
                //Logger.LogError(ex, "Error loading report data");
            }
        }
        private void ApplyCustomPanelBorder(XtraReport report)
        {
            

        var panel = report.Bands
                .SelectMany(b => b.Controls.OfType<XRPanel>())
                .FirstOrDefault(x => x.Name == "xrPanel3");
            bool leftExists = panel.Controls.OfType<XRPanel>().Any(p => p.Tag?.ToString() == LeftBorderTag);

            if (panel == null) return;

            // ---- MAIN PANEL (LEFT, TOP, RIGHT = 1) ----
            //panel.Controls.Clear();

            panel.Borders = BorderSide.Top | BorderSide.Right | BorderSide.Bottom;
            panel.BorderWidth = 1f;
            panel.BorderColor = Color.Gainsboro;
            panel.BorderDashStyle = BorderDashStyle.Solid;
            if (!leftExists)
            {
                var leftBorder = new XRPanel
                {
                    WidthF = 3f,
                    HeightF = panel.HeightF, // <-- Ensure it matches the parent's height
                    LocationF = new PointF(0, 0), // Align top-left
                   // Dock = (XRDockStyle)DockStyle.Left,
                    Borders = BorderSide.Right,     // Right side of fake panel becomes the left border visually
                    BorderWidth = 3f,
                    BorderColor = Color.DarkBlue,
                    BorderDashStyle = BorderDashStyle.Solid,
                    Tag = LeftBorderTag
                };

                panel.Controls.Add(leftBorder);

                // Make sure all child controls (data) are above this fake border
                leftBorder.SendToBack();
            }
        }


        private void PageInfo_BeforePrint(object sender, PrintEventArgs e)
        {
            var pageInfo = sender as XRPageInfo;
            if (pageInfo != null)
            {
                pageInfo.Text = ConvertToArabicDigits(pageInfo.Text);
            }
        }

        private string ConvertToArabicDigits(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            return input.Replace('0', '٠').Replace('1', '١').Replace('2', '٢').Replace('3', '٣')
                       .Replace('4', '٤').Replace('5', '٥').Replace('6', '٦').Replace('7', '٧')
                       .Replace('8', '٨').Replace('9', '٩');
        }

        private List<int> ReadMultiValueIds(object value)
        {
            if (value == null) return new List<int>();

            if (value is IEnumerable<object> array)
            {
                return array
                    .Select(v => v.ToString())
                    .SelectMany(v => v.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Where(v => int.TryParse(v.Trim(), out _))
                    .Select(int.Parse)
                    .ToList();
            }

            return value.ToString()
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Where(v => int.TryParse(v.Trim(), out _))
                .Select(int.Parse)
                .ToList();
        }
        public async Task<IActionResult> CommprehensiveReport()
        {
            var report = new ComprehensiveReport();

            var tenantId = _abpSession.TenantId ?? 0;
            var userId = _abpSession.UserId ?? 0L;
            report.Parameters["TenantId"].Value = tenantId;
            report.Parameters["UserId"].Value = userId;
            var viewModel = new ComprehensiveReportViewModel();

            // Get hierarchical strategy data
            var strategies = await _objectivesAppService.GetAllData();
            viewModel.Strategies = strategies ?? new List<MRM.Dtos.DashboardStrategyDto>();
            viewModel.HierarchyJson = JsonConvert.SerializeObject(strategies);

            // Get department distribution data
            IEnumerable<dynamic> deptData = await _objectivesAppService.ByObjectiveDepartmentCount();
            if (deptData != null && deptData.Any())
            {
                viewModel.DepartmentCountsJson = JsonConvert.SerializeObject(deptData.Select(c => (int)c.Series).ToArray());
                viewModel.DepartmentLabelsJson = JsonConvert.SerializeObject(deptData.Select(c => (string)c.DisplayName).ToArray());
            }

            // Get level distribution data
            IEnumerable<dynamic> levelData = await _objectivesAppService.ByObjectiveLevelCount();
            if (levelData != null && levelData.Any())
            {
                viewModel.LevelCountsJson = JsonConvert.SerializeObject(levelData.Select(c => (int)c.Series).ToArray());
                viewModel.LevelLabelsJson = JsonConvert.SerializeObject(levelData.Select(c => (string)c.LevelName).ToArray());
            }

            // Get all objectives for summary statistics
            var allObjectives = await _objectivesAppService.GetAll(new GetAllObjectivesInput
            {
                MaxResultCount = int.MaxValue,
                SkipCount = 0
            });

            if (allObjectives?.Items != null)
            {
                viewModel.AllObjectives = allObjectives.Items.ToList();
                viewModel.TotalObjectives = allObjectives.TotalCount;

                // Calculate status counts
                viewModel.CompletedCount = allObjectives.Items.Count(o => o.Objective?.Status == 4 || o.Objective?.Progress == 100);
                viewModel.InProgressCount = allObjectives.Items.Count(o => o.Objective?.Status == 2 || (o.Objective?.Progress > 0 && o.Objective?.Progress < 100));
                viewModel.NotStartedCount = allObjectives.Items.Count(o => o.Objective?.Status == 1 || o.Objective?.Progress == 0 || o.Objective?.Progress == null);

                // At risk: in progress but past due date
                viewModel.AtRiskCount = allObjectives.Items.Count(o =>
                    o.Objective?.DueDate.HasValue == true &&
                    o.Objective.DueDate.Value < DateTime.Now &&
                    o.Objective?.Progress < 100);

                // On track: in progress and on schedule
                viewModel.OnTrackCount = allObjectives.Items.Count(o =>
                    o.Objective?.Progress > 0 &&
                    o.Objective?.Progress < 100 &&
                    (o.Objective?.DueDate == null || o.Objective.DueDate.Value >= DateTime.Now));

                // Overdue: past due date and not completed
                viewModel.OverdueCount = allObjectives.Items.Count(o =>
                    o.Objective?.DueDate.HasValue == true &&
                    o.Objective.DueDate.Value < DateTime.Now &&
                    o.Objective?.Status != 4 &&
                    o.Objective?.Progress < 100);

                // Average progress
                var progressValues = allObjectives.Items
                    .Where(o => o.Objective?.Progress.HasValue == true)
                    .Select(o => o.Objective.Progress.Value);
                viewModel.AverageProgress = progressValues.Any() ? (decimal)progressValues.Average() : 0;

                // Total budget - property not available on ObjectiveDto
                viewModel.TotalBudget = 0;

                // Build timeline data for Gantt
                var timelineData = allObjectives.Items
                    .Where(o => o.Objective?.FromDate.HasValue == true || o.Objective?.ToDate.HasValue == true)
                    .Select(o => new
                    {
                        id = o.Objective.Id,
                        title = o.Objective.Title ?? o.Objective.Description,
                        start = o.Objective.FromDate?.ToString("yyyy-MM-dd") ?? o.Objective.StartDate?.ToString("yyyy-MM-dd"),
                        end = o.Objective.ToDate?.ToString("yyyy-MM-dd") ?? o.Objective.EndDate?.ToString("yyyy-MM-dd"),
                        progress = o.Objective.Progress ?? 0,
                        level = o.ObjectiveLevelLevelName,
                        parentId = o.Objective.ParentId,
                        status = o.Objective.Status
                    }).ToList();
                viewModel.TimelineJson = JsonConvert.SerializeObject(timelineData);
            }

            var filteredObjectives = FilterObjectivesWithKeyResults(viewModel.Strategies);

            // 6️⃣ Build HTML
            var htmlContent = BuildHtml(filteredObjectives);
            var htmlContent1 = BuildHtmlCheck1(filteredObjectives);
            var htmlContent2 = BuildHtmlCheck2(filteredObjectives);
            var model = new ComprehensiveReportView()
            {
                 Comprehensive = htmlContent1,
                 ComprehensiveCheck = htmlContent2,
            };

            report.DataSource = new List<ComprehensiveReportView> { model };

            return View(report);
        }
        private List<DashboardStrategyDto> FilterObjectivesWithKeyResults(
     List<DashboardStrategyDto> nodes)
        {
            var result = new List<DashboardStrategyDto>();

            if (nodes == null)
                return result;

            foreach (var node in nodes)
            {
                if (node.Type == "Objective")
                {
                    result.Add(new DashboardStrategyDto
                    {
                        Type = node.Type,
                        Description = node.Description,
                        Department = node.Department,
                        Responsibility = node.Responsibility,
                        Progress = node.Progress,
                        FromDate = node.FromDate,
                        ToDate = node.ToDate,
                        SubStrategy = node.SubStrategy?
                            .Where(x => x.Type == "KeyResult")
                            .ToList()
                    });
                }

                if (node.SubStrategy != null && node.SubStrategy.Any())
                {
                    result.AddRange(FilterObjectivesWithKeyResults(node.SubStrategy));
                }
            }

            return result;
        }

        private string BuildHtml(List<DashboardStrategyDto> objectives)
        {
            var sb = new StringBuilder();

            sb.AppendLine("</body>");
            sb.AppendLine("</html>");
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html><head>");
            sb.AppendLine("<meta charset='utf-8'>");
            sb.AppendLine("<style>");
            // Modern CSS with flexbox - fully supported by Blink (Chromium) rendering engine
            sb.AppendLine(@"
                * { box-sizing: border-box; }
                body { font-family: 'Segoe UI', Arial, Helvetica, sans-serif; font-size: 11px; color: #333; margin: 0; padding: 10px 20px; background: #fff; }

                /* Objective Card */
                .objective-card { margin-bottom: 16px; border: 1px solid #ddd; border-radius: 8px; overflow: hidden; page-break-inside: avoid; box-shadow: 0 2px 4px rgba(0,0,0,0.05); }
                .objective-header { background: linear-gradient(135deg, #000080 0%, #1a237e 100%); color: #fff; padding: 10px 15px; font-weight: bold; font-size: 13px; }
                .objective-body { padding: 15px; background: #fafbfc; border-left: 4px solid #000080; }
                .objective-title { font-size: 14px; font-weight: bold; color: #1a1a2e; margin-bottom: 10px; line-height: 1.4; }

                /* Meta Info with flexbox */
                .meta-row { display: flex; flex-wrap: wrap; gap: 20px; margin-bottom: 12px; padding: 8px 0; border-bottom: 1px dashed #ddd; }
                .meta-item { font-size: 11px; color: #555; }
                .meta-item strong { color: #333; margin-right: 4px; }

                /* Key Results Section */
                .kr-section { margin: 12px 0 0 20px; border-left: 3px solid #4169E1; border-radius: 0 8px 8px 0; background: linear-gradient(to right, #f0f4ff, #fff); overflow: hidden; }
                .kr-header { background: linear-gradient(135deg, #4169E1 0%, #5c6bc0 100%); color: #fff; padding: 8px 12px; font-weight: bold; font-size: 11px; }
                .kr-body { padding: 12px; }

                /* Key Result Item */
                .kr-item { background: #fff; border: 1px solid #e0e0e0; margin-bottom: 10px; padding: 10px 12px; border-radius: 6px; box-shadow: 0 1px 3px rgba(0,0,0,0.04); }
                .kr-item:last-child { margin-bottom: 0; }
                .kr-item-row { display: flex; align-items: flex-start; gap: 10px; }
                .kr-number { flex: 0 0 auto; width: 22px; height: 22px; background: linear-gradient(135deg, #4169E1, #5c6bc0); color: #fff; text-align: center; line-height: 22px; font-size: 10px; font-weight: bold; border-radius: 50%; }
                .kr-content { flex: 1; }
                .kr-title { font-size: 12px; font-weight: bold; color: #333; margin-bottom: 8px; }

                /* Key Result Details with flexbox */
                .kr-details { display: flex; flex-wrap: wrap; gap: 15px; margin-bottom: 10px; padding-bottom: 8px; border-bottom: 1px solid #eee; }
                .kr-detail-item { font-size: 10px; color: #666; }
                .kr-detail-item strong { color: #333; }

                /* Progress Bar */
                .progress-container { display: flex; align-items: center; gap: 10px; }
                .progress-bar { flex: 1; height: 10px; background: #e9ecef; border-radius: 5px; overflow: hidden; }
                .progress-fill { height: 100%; border-radius: 5px; transition: width 0.3s; }
                .progress-blue { background: linear-gradient(90deg, #4169E1, #7986cb); }
                .progress-green { background: linear-gradient(90deg, #28a745, #66bb6a); }
                .progress-red { background: linear-gradient(90deg, #dc3545, #e57373); }
                .progress-yellow { background: linear-gradient(90deg, #ffc107, #ffca28); }
                .progress-text { font-size: 11px; font-weight: bold; color: #333; min-width: 40px; text-align: right; }

                /* No data message */
                .no-data { text-align: center; padding: 60px 20px; color: #666; font-size: 14px; }
            ");
            sb.AppendLine("</style></head><body>");

            // Objectives content (header is in PDF template, repeats on all pages)
            if (objectives != null && objectives.Any())
            {
                // Objectives content
                int index = 1;
                foreach (var obj in objectives)
                {
                    sb.AppendLine("<div class='objective-card'>");
                    sb.AppendLine($"<div class='objective-header'>{L("Objective")} {index}</div>");
                    sb.AppendLine("<div class='objective-body'>");
                    sb.AppendLine($"<div class='objective-title'>{obj.Description}</div>");

                    // Meta info using flexbox
                    sb.AppendLine("<div class='meta-row'>");
                    sb.AppendLine($"<span class='meta-item'><strong>{L("Department")}:</strong> {obj.Department ?? "-"}</span>");
                    sb.AppendLine($"<span class='meta-item'><strong>{L("Responsibility")}:</strong> {obj.Responsibility ?? "-"}</span>");
                    sb.AppendLine($"<span class='meta-item'><strong>{L("Period")}:</strong> {FormatPeriod(obj.FromDate, obj.ToDate)}</span>");
                    sb.AppendLine($"<span class='meta-item'><strong>{L("Progress")}:</strong> {obj.Progress}%</span>");
                    sb.AppendLine("</div>");

                    // Key Results
                    if (obj.SubStrategy != null && obj.SubStrategy.Any())
                    {
                        sb.AppendLine("<div class='kr-section'>");
                        sb.AppendLine($"<div class='kr-header'>{L("KeyResults")} ({obj.SubStrategy.Count})</div>");
                        sb.AppendLine("<div class='kr-body'>");

                        int krIndex = 1;
                        foreach (var kr in obj.SubStrategy)
                        {
                            var progressColor = GetProgressColor((int)kr.Progress, kr.ToDate);
                            var startDisplay = FormatValueWithMetric(kr.StartValue ?? "0", kr.Metric);
                            var targetDisplay = FormatValueWithMetric(kr.TargetValue, kr.Metric);

                            sb.AppendLine("<div class='kr-item'>");
                            sb.AppendLine("<div class='kr-item-row'>");
                            sb.AppendLine($"<span class='kr-number'>{krIndex}</span>");
                            sb.AppendLine("<div class='kr-content'>");
                            sb.AppendLine($"<div class='kr-title'>{kr.Description}</div>");

                            // Details with flexbox - Always show Start, Target, Metric/ResultType, Responsibility
                            sb.AppendLine("<div class='kr-details'>");
                            sb.AppendLine($"<span class='kr-detail-item'><strong>{L("Start")}:</strong> {startDisplay}</span>");
                            sb.AppendLine($"<span class='kr-detail-item'><strong>{L("Target")}:</strong> {(string.IsNullOrEmpty(targetDisplay) || targetDisplay == "-" ? "-" : targetDisplay)}</span>");
                            sb.AppendLine($"<span class='kr-detail-item'><strong>{L("ResultType")}:</strong> {(string.IsNullOrEmpty(kr.Metric) ? "-" : kr.Metric)}</span>");
                            sb.AppendLine($"<span class='kr-detail-item'><strong>{L("Responsibility")}:</strong> {kr.Responsibility ?? "-"}</span>");
                            sb.AppendLine("</div>");

                            // Progress bar with flexbox
                            sb.AppendLine("<div class='progress-container'>");
                            sb.AppendLine($"<div class='progress-bar'><div class='progress-fill {progressColor}' style='width:{kr.Progress}%;'></div></div>");
                            sb.AppendLine($"<span class='progress-text'>{kr.Progress}%</span>");
                            sb.AppendLine("</div>");

                            sb.AppendLine("</div>");
                            sb.AppendLine("</div>");
                            sb.AppendLine("</div>");
                            krIndex++;
                        }

                        sb.AppendLine("</div></div>");
                    }

                    sb.AppendLine("</div></div>");
                    index++;
                }
            }
            else
            {
                sb.AppendLine($"<div class='no-data'>{L("NoObjectivesFound")}</div>");
            }

            sb.AppendLine("</body></html>");
            return sb.ToString();
        }
        private string BuildHtmlCheck1(List<DashboardStrategyDto> objectives)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'>");
            sb.AppendLine("<style>");
            sb.AppendLine(@"
                * { box-sizing: border-box; }
                body { font-family: 'Segoe UI', Arial, Helvetica, sans-serif; font-size: 11px; color: #333; margin: 0; padding: 10px 20px; background: #fff; }
                .progress-blue { background: linear-gradient(90deg, #4169E1, #7986cb); }
                .progress-green { background: linear-gradient(90deg, #28a745, #66bb6a); }
                .progress-red { background: linear-gradient(90deg, #dc3545, #e57373); }
                .progress-yellow { background: linear-gradient(90deg, #ffc107, #ffca28); }
           ");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");

            // Objectives content
            if (objectives != null && objectives.Any())
            {
                int index = 1;
                foreach (var obj in objectives)
                {
                    // Main Objective Table
                    sb.AppendLine("<table style='border:0px; width:100%; border-left:3px solid #000080; margin-top:15px !important; margin-bottom:15px !important;'>");

                    // Objective Header
                    sb.AppendLine($"<tr style='background-color:#000080;'>");
                    sb.AppendLine($"<th style='color: white; text-align: left; padding: 6px;'>{L("Objective")} {index}</th>");
                    sb.AppendLine("</tr>");

                    // Title Row
                    sb.AppendLine("<tr>");
                    sb.AppendLine($"<td style='padding: 6px;'>{obj.Description}</td>");
                    sb.AppendLine("</tr>");

                    // Meta Info Row
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<td style='padding: 6px;'>");
                    sb.AppendLine($"<span style='display: inline-block; font-size: 11px; color: #555; margin-right: 25px !important;'>");
                    sb.AppendLine($"<strong style='color: #222;'>{L("Department")}:</strong> {obj.Department ?? "-"}");
                    sb.AppendLine("</span>");
                    sb.AppendLine($"<span style='display: inline-block; font-size: 11px; color: #555; margin-right: 25px !important;'>");
                    sb.AppendLine($"<strong style='color: #222;'>{L("Responsibility")}:</strong> {obj.Responsibility ?? "-"}");
                    sb.AppendLine("</span>");
                    sb.AppendLine($"<span style='display: inline-block; font-size: 11px; color: #555; margin-right: 25px !important;'>");
                    sb.AppendLine($"<strong style='color: #222;'>{L("Period")}:</strong> {FormatPeriod(obj.FromDate, obj.ToDate)}");
                    sb.AppendLine("</span>");
                    sb.AppendLine($"<span style='display: inline-block; font-size: 11px; color: #555;'>");
                    sb.AppendLine($"<strong style='color: #222;'>{L("Progress")}:</strong> {obj.Progress}%");
                    sb.AppendLine("</span>");
                    sb.AppendLine("</td>");
                    sb.AppendLine("</tr>");

                    // HR Line
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<td style='padding: 6px;'><span><hr></span></td>");
                    sb.AppendLine("</tr>");

                    // Key Results Section
                    if (obj.SubStrategy != null && obj.SubStrategy.Any())
                    {
                        sb.AppendLine("<tr>");
                        sb.AppendLine("<td style='padding-left:5px; padding-right:5px'>");

                        // Inner Key Result Table
                        sb.AppendLine("<table style='border:0px; width:100%; border-left:3px solid #4169E1; border-spacing: 0px'>");

                        // Key Result Header
                        sb.AppendLine("<tr style='background-color: #4169E1;'>");
                        sb.AppendLine($"<th colspan='2' style='color: white; text-align: left; padding: 6px !important;'>{L("KeyResults")} {obj.SubStrategy.Count}</th>");
                        sb.AppendLine("</tr>");

                        int krIndex = 1;
                        foreach (var kr in obj.SubStrategy)
                        {
                            
                            var progressColor = GetProgressColor((int)kr.Progress, kr.ToDate);
                            var startDisplay = FormatValueWithMetric(kr.StartValue ?? "0", kr.Metric);
                            var targetDisplay = FormatValueWithMetric(kr.TargetValue, kr.Metric);

                            // Nested table with margin
                            sb.AppendLine("<tr>");
                            sb.AppendLine("<td colspan='2' style='padding: 0; background: transparent;'>");
                            sb.AppendLine("<table style='width:100%; border-collapse: collapse; border-spacing: 15px; margin: 15px auto; background: transparent;'>");

                            // KR Number and Title
                            sb.AppendLine("<tr>");
                            sb.AppendLine($"<td rowspan='4' style='width: 30px; padding: 6px; border-left:1px solid #a6a9ad; border-top:1px solid #a6a9ad; border-bottom:1px solid #a6a9ad; vertical-align: top; background: white;'>");
                            sb.AppendLine($"<span style='padding:5px; font-weight: bold;'>{krIndex}</span>");
                            sb.AppendLine("</td>");
                            sb.AppendLine($"<td style='padding: 6px; border-top:1px solid #a6a9ad; border-right:1px solid #a6a9ad; background: white; font-weight: bold;'>");
                            sb.AppendLine($"{kr.Description}");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            // KR Details
                            sb.AppendLine("<tr>");
                            sb.AppendLine("<td style='padding: 6px; border-right:1px solid #a6a9ad; background: white;'>");
                            sb.AppendLine($"<span style='display: inline-block; font-size: 11px; color: #666; margin-right: 20px;'>");
                            sb.AppendLine($"<strong style='color: #333;'>{L("Start")}:</strong> {startDisplay}");
                            sb.AppendLine("</span>");
                            sb.AppendLine($"<span style='display: inline-block; font-size: 11px; color: #666; margin-right: 20px;'>");
                            sb.AppendLine($"<strong style='color: #333;'>{L("Target")}:</strong> {(string.IsNullOrEmpty(targetDisplay) || targetDisplay == "-" ? "-" : targetDisplay)}");
                            sb.AppendLine("</span>");
                            sb.AppendLine($"<span style='display: inline-block; font-size: 11px; color: #666; margin-right: 20px !important;'>");
                            sb.AppendLine($"<strong style='color: #333;'>{L("ResultType")}:</strong> {(string.IsNullOrEmpty(kr.Metric) ? "-" : kr.Metric)}");
                            sb.AppendLine("</span>");
                            sb.AppendLine($"<span style='display: inline-block; font-size: 11px; color: #666;'>");
                            sb.AppendLine($"<strong style='color: #333;'>{L("Responsibility")}:</strong> {kr.Responsibility ?? "-"}");
                            sb.AppendLine("</span>");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            // HR Line
                            sb.AppendLine("<tr>");
                            sb.AppendLine("<td style='border-right:1px solid #a6a9ad; background: white; padding: 0 6px;'>");
                            sb.AppendLine("<hr style='margin: 0px 0;'>");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            // Progress Bar
                            sb.AppendLine("<tr>");
                            sb.AppendLine("<td style='padding: 6px; border-right:1px solid #a6a9ad; border-bottom:1px solid #a6a9ad; background: white;'>");
                            sb.AppendLine("<div style='background: #eee; border-radius: 4px; overflow: hidden; width: 200px;'>");
                            sb.AppendLine($"<div style='width: {kr.Progress}%; background: {progressColor}; color: white; padding: 4px 8px; text-align: center; font-size: 12px;'>");
                            sb.AppendLine($"{kr.Progress}%");
                            sb.AppendLine("</div>");
                            sb.AppendLine("</div>");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            sb.AppendLine("</table>");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            krIndex++;
                        }

                        sb.AppendLine("</table>");
                        sb.AppendLine("</td>");
                        sb.AppendLine("</tr>");
                    }

                    sb.AppendLine("</table>");
                    index++;
                }
            }
            else
            {
                sb.AppendLine($"<div style='padding: 20px; text-align: center; color: #666;'>{L("NoObjectivesFound")}</div>");
            }

            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }

        // Helper method for progress color
        private string BuildHtmlCheck2(List<DashboardStrategyDto> objectives)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'>");
            sb.AppendLine("<style>");
            sb.AppendLine(@"
        * { box-sizing: border-box; }
        body { font-family: 'Segoe UI', Arial, Helvetica, sans-serif; font-size: 11px; color: #333; margin: 0; padding: 10px 20px; background: #fff; }
        .progress-blue { background: linear-gradient(90deg, #4169E1, #7986cb); }
        .progress-green { background: linear-gradient(90deg, #28a745, #66bb6a); }
        .progress-red { background: linear-gradient(90deg, #dc3545, #e57373); }
        .progress-yellow { background: linear-gradient(90deg, #ffc107, #ffca28); }
        
        /* Fix for column spacing */
        .kr-main-table { 
            border-collapse: collapse; 
            width: 100%; 
        }
        .kr-number-col { 
            width: 50px; 
            text-align: center; 
            vertical-align: top; 
            background: #f9f9f9;
            font-weight: bold;
        }
        .kr-content-col { 
            width: calc(100% - 50px); 
            vertical-align: top; 
        }
        .kr-details-container {
            display: flex;
            flex-wrap: wrap;
            gap: 25px;
            align-items: center;
        }
        hr {
            margin: 8px 0;
            border: 0;
            border-top: 1px solid #e0e0e0;
        }
    ");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");

            // Objectives content
            if (objectives != null && objectives.Any())
            {
                int index = 1;
                foreach (var obj in objectives)
                {
                    // Get dynamic color for objective progress
                    var objectiveProgressColor = GetProgressColor1((int)obj.Progress, obj.ToDate);

                    // Main Objective Table
                    sb.AppendLine("<table style='border:0px; width:100%; border-left:3px solid #000080; margin-top:15px !important; margin-bottom:15px !important; border-collapse: collapse;'>");

                    // Objective Header
                    sb.AppendLine($"<tr style='background-color:#000080;'>");
                    sb.AppendLine($"<th style='color: white; text-align: left; padding: 4px 8px;'>{L("Objective")} {index}</th>");
                    sb.AppendLine("</tr>");

                    // Title Row
                    sb.AppendLine("<tr>");
                    sb.AppendLine($"<td style='padding: 4px 8px; font-weight: 600;'>{obj.Description}</td>");
                    sb.AppendLine("</tr>");

                    // Meta Info Row with dynamic color
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<td style='padding: 4px 8px;'>");
                    sb.AppendLine("<div style='display: flex; flex-wrap: wrap; gap: 25px; align-items: center;'>");
                    sb.AppendLine($"<span style='font-size: 11px; color: #555;'>");
                    sb.AppendLine($"<strong style='color: #222;'>{L("Department")}:</strong> {obj.Department ?? "-"}");
                    sb.AppendLine("</span>");
                    sb.AppendLine($"<span style='font-size: 11px; color: #555;'>");
                    sb.AppendLine($"<strong style='color: #222;'>{L("Responsibility")}:</strong> {obj.Responsibility ?? "-"}");
                    sb.AppendLine("</span>");
                    sb.AppendLine($"<span style='font-size: 11px; color: #555;'>");
                    sb.AppendLine($"<strong style='color: #222;'>{L("Period")}:</strong> {FormatPeriod(obj.FromDate, obj.ToDate)}");
                    sb.AppendLine("</span>");
                    sb.AppendLine($"<span style='font-size: 11px; color: #555;'>");
                    sb.AppendLine($"<strong style='color: #222;'>{L("Progress")}:</strong> ");
                    sb.AppendLine($"<span style='color: {objectiveProgressColor}; font-weight: bold;'>{obj.Progress}%</span>");
                    sb.AppendLine("</span>");
                    sb.AppendLine("</div>");
                    sb.AppendLine("</td>");
                    sb.AppendLine("</tr>");

                    // HR Line
                    sb.AppendLine("<tr>");
                    sb.AppendLine("<td style='padding: 0 8px;'><hr style='margin: 0px; border: 0; border-top: 1px solid #a6a9ad;'></td>");
                    sb.AppendLine("</tr>");

                    // Key Results Section
                    if (obj.SubStrategy != null && obj.SubStrategy.Any())
                    {
                        sb.AppendLine("<tr>");
                        sb.AppendLine("<td style='padding-left:7px; padding-right:7px; padding-top:5px;'>");

                        // Inner Key Result Table
                        sb.AppendLine("<table style='border:0px; width:100%; border-left:3px solid #4169E1; border-spacing: 0px; border-collapse: collapse;'>");

                        // Key Result Header
                        sb.AppendLine("<tr style='background-color: #4169E1;'>");
                        sb.AppendLine($"<th colspan='2' style='color: white; text-align: left; padding: 8px 10px !important;'>{L("KeyResults")} ({obj.SubStrategy.Count})</th>");
                        sb.AppendLine("</tr>");

                        int krIndex = 1;
                        foreach (var kr in obj.SubStrategy)
                        {
                            // Get dynamic color for each KR
                            var progressColor = GetProgressColor((int)kr.Progress, kr.ToDate);
                            var startDisplay = FormatValueWithMetric(kr.StartValue ?? "0", kr.Metric);
                            var targetDisplay = FormatValueWithMetric(kr.TargetValue, kr.Metric);

                            // Nested table with proper column spacing
                            sb.AppendLine("<tr>");
                            sb.AppendLine("<td colspan='2' style='padding: 0; background: transparent;'>");
                            sb.AppendLine("<table class='kr-main-table' style='width:100%; border-collapse: collapse; margin: 12px; background: white;'>");

                            // KR Number and Title Row
                            sb.AppendLine("<tr>");
                            sb.AppendLine($"<td rowspan='4' class='kr-number-col' style='width: 50px; padding: 6px; border-left: 1px solid #a6a9ad; border-top: 1px solid #a6a9ad; border-bottom: 1px solid #a6a9ad; vertical-align: top; text-align: center; background: #f5f5f5; font-weight: bold;'>");
                            sb.AppendLine($"{krIndex}");
                            sb.AppendLine("</td>");
                            sb.AppendLine($"<td class='kr-content-col' style='padding: 6px; border-top: 1px solid #a6a9ad;border-right: 1px solid #a6a9ad; background: white; font-weight: bold;'>");
                            sb.AppendLine($"{kr.Description}");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            // KR Details Row
                            sb.AppendLine("<tr>");
                            sb.AppendLine($"<td class='kr-content-col' style='padding: 6px; border-right: 1px solid #a6a9ad;border-right: 1px solid #a6a9a background: white;'>");
                            sb.AppendLine("<div class='kr-details-container'>");
                            sb.AppendLine($"<span style='font-size: 11px; color: #666; white-space: nowrap;'>");
                            sb.AppendLine($"<strong style='color: #333;'>{L("Start")}:</strong> {startDisplay}");
                            sb.AppendLine("</span>");
                            sb.AppendLine($"<span style='font-size: 11px; color: #666; white-space: nowrap;'>");
                            sb.AppendLine($"<strong style='color: #333;'>{L("Target")}:</strong> {(string.IsNullOrEmpty(targetDisplay) || targetDisplay == "-" ? "-" : targetDisplay)}");
                            sb.AppendLine("</span>");
                            sb.AppendLine($"<span style='font-size: 11px; color: #666; white-space: nowrap;'>");
                            sb.AppendLine($"<strong style='color: #333;'>{L("ResultType")}:</strong> {(string.IsNullOrEmpty(kr.Metric) ? "-" : kr.Metric)}");
                            sb.AppendLine("</span>");
                            sb.AppendLine($"<span style='font-size: 11px; color: #666; white-space: nowrap;'>");
                            sb.AppendLine($"<strong style='color: #333;'>{L("Responsibility")}:</strong> {kr.Responsibility ?? "-"}");
                            sb.AppendLine("</span>");
                            sb.AppendLine("</div>");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            // HR Line Row
                            sb.AppendLine("<tr>");
                            sb.AppendLine($"<td class='kr-content-col' style='padding: 3px; border-right: 1px solid #a6a9ad;  background: white;'>");
                            sb.AppendLine("<hr style='margin: 0; border: 0; border-top: 1px solid #e0e0e0;'>");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            // Progress Bar Row with dynamic color
                            sb.AppendLine("<tr>");
                            sb.AppendLine($"<td class='kr-content-col' style='padding: 6px; background: white;border-right: 1px solid #a6a9ad;border-bottom: 1px solid #a6a9ad;'>");
                            sb.AppendLine("<div style='display: flex; align-items: center; gap: 15px;'>");
                            sb.AppendLine("<div style='display: flex; align-items: center; gap: 10px; flex-wrap: wrap;'>");
                            sb.AppendLine("<div style='background: #eee; border-radius: 4px; overflow: hidden; width: 200px; height: 20px;'>");
                            sb.AppendLine($"<div style='width: {kr.Progress}%; background: {progressColor}; color: white; display: flex; align-items: center; justify-content: center; height: 100%; font-size: 11px; font-weight: bold;'>");
                            sb.AppendLine($"{kr.Progress}%");
                            sb.AppendLine("</div>");
                            sb.AppendLine("</div>");

                            // Overdue indicator
                            if (kr.ToDate.HasValue && kr.ToDate.Value < DateTime.Now && kr.Progress < 100)
                            {
                                sb.AppendLine("<span style='color: #dc3545; font-size: 11px; font-weight: bold;'>(Overdue)</span>");
                            }

                            sb.AppendLine("</div>");
                            sb.AppendLine("</div>");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            sb.AppendLine("</table>");
                            sb.AppendLine("</td>");
                            sb.AppendLine("</tr>");

                            // Add spacing between KR items
                            if (krIndex < obj.SubStrategy.Count)
                            {
                                sb.AppendLine("<tr><td colspan='2' style='height: 10px;'></td></tr>");
                            }

                            krIndex++;
                        }

                        sb.AppendLine("</table>");
                        sb.AppendLine("</td>");
                        sb.AppendLine("</tr>");
                    }

                    sb.AppendLine("</table>");
                    index++;
                }
            }
            else
            {
                sb.AppendLine($"<div style='padding: 20px; text-align: center; color: #666;'>{L("NoObjectivesFound")}</div>");
            }

            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }

        // Move the GetProgressColor function OUTSIDE of BuildHtmlCheck1, 
        // either as a private method in your class or as a local function at the top of BuildHtmlCheck1

        // Option 1: Private method in your class (recommended)
        private string GetProgressColor1(int progress, DateTime? dueDate = null)
        {
            // Check if overdue
            if (dueDate.HasValue && dueDate.Value < DateTime.Now && progress < 100)
            {
                return "#dc3545"; // Red for overdue
            }

            // Color based on progress percentage
            if (progress >= 75)
                return "#28a745"; // Green
            else if (progress >= 50)
                return "#ffc107"; // Yellow
            else if (progress >= 25)
                return "#fd7e14"; // Orange
            else
                return "#dc3545"; // Red
        }
    }
    public class ReportContext
    {
        public int TenantId { get; set; }
        public long UserId { get; set; }
    }
}