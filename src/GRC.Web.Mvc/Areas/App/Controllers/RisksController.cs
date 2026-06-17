using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Runtime.Caching;
using OpenAI;
using DevExpress.DashboardWeb;
using DevExpress.DataAccess.ObjectBinding;
using DevExpress.ReportServer.ServiceModel.DataContracts;
using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.ReportDesigner.Native;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Authorization;
using GRC.Configuration;
using GRC.Inspection.Dtos;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.RiskHazards;
using GRC.Web.Areas.App.Models.Risks;
using GRC.Web.Areas.App.Models.RiskDashboard;
using GRC.MRM;
using GRC.MRM.Dtos;
using Newtonsoft.Json;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using GRC.Web.Session;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NPOI.XWPF.UserModel;
using OpenAI.Chat;
using Stripe;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GRC.Storage;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Risks)]
    public class RisksController : GRCControllerBase
    {
        private readonly IRisksAppService _risksAppService;
        private readonly IRiskHazardsAppService _riskHazardsAppService;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly ICacheManager _cacheManager;
        private readonly IRiskActivitiesAppService _riskActivitiesAppService;
        private readonly IRiskTypesAppService _riskTypesAppService;
        private readonly IRiskMatrixesAppService _riskMatrixesAppService;
        private readonly IRiskControlsAppService _riskControlsAppService;
        private readonly IRiskMitigationsAppService _riskMitigationsAppService;
        private readonly ITodolistsAppService _todolistsAppService;
        private readonly ITempFileCacheManager _tempFileCacheManager;

        public RisksController(
            ICacheManager cacheManager,
            IAppConfigurationAccessor configurationAccessor,
            IRiskTypesAppService riskTypesAppService,
            IPerRequestSessionCache sessionCache,
            IRisksAppService risksAppService,
            IRiskHazardsAppService riskHazardsAppService,
            IRiskActivitiesAppService riskActivitiesAppService,
            IRiskMatrixesAppService riskMatrixesAppService,
            IRiskControlsAppService riskControlsAppService,
            IRiskMitigationsAppService riskMitigationsAppService,
            ITodolistsAppService todolistsAppService,
            ITempFileCacheManager tempFileCacheManager)
        {
            _risksAppService = risksAppService;
            _riskHazardsAppService = riskHazardsAppService;
            _appConfiguration = configurationAccessor.Configuration;
            _cacheManager = cacheManager;
            _riskActivitiesAppService = riskActivitiesAppService;
            _riskTypesAppService = riskTypesAppService;
            _riskMatrixesAppService = riskMatrixesAppService;
            _riskControlsAppService = riskControlsAppService;
            _riskMitigationsAppService = riskMitigationsAppService;
            _todolistsAppService = todolistsAppService;
            _tempFileCacheManager = tempFileCacheManager;
        }

        public async Task<ActionResult> Index()
        {
            var model = new RisksViewModel
            {
                FilterText = "",
                RiskAssessmentTypeList =  await _risksAppService.GetAllRiskTypeForTableDropdown(),
                DepartmentList = await _risksAppService.GetAllDepartmentForTableDropdown(),
                RiskAutoCode = await _risksAppService.GetAllRiskAutoCodeForTableDropdown(),
                //DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                //DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),
                //DocumentManagementUserList = await _documentManagementsAppService.GetAllUserForTableDropdown(),

            };

            return View(model);
        }

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Risk");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
        }

        public async Task<ActionResult> DesignReport(int id)
        {
            return View();
        }

        //public async Task<GetRiskForViewDto> GetRiskReport(int id)
        //{
        //    var Report = await _risksAppService.GetRiskReport(id);

        //    // Create an object data source  

        //    var model = new RiskViewModel()
        //    {
        //        Risks = Report.Risks,
        //        LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync(),
        //        ToolName = Report.ToolName
        //    };
        //    return model;
        //}

        //public async Task<ActionResult> DisplayReport(int id)
        //{
        //    XtraReport myReport = new XtraReport();
        //    var Report = await _risksAppService.GetRiskReport(id);

        //    // Create an object data source  

        //    var model = new RiskViewModel()
        //    {
        //        Risks = Report.Risks,
        //        LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync(),
        //        ToolName = Report.ToolName
        //    };
        //    ObjectDataSource objectDataSource = new ObjectDataSource();
        //    objectDataSource.DataSource = model;
        //    myReport.DataSource = objectDataSource;
        //    return View(myReport);
        //}
        public ActionResult Setup()
        {

            var model = new RisksViewModel
            {
                FilterText = ""
            };

            return View(model);
        }


        [Produces("text/event-stream")]
        [HttpGet]
        public async Task GetEvents()
        {
            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");

            for (var i = 0; i < 10; i++)
            {
                await response.WriteAsync($"data: Message {i + 1}\n\n");
                await response.Body.FlushAsync();
                await Task.Delay(1000);
            }
        }
        [AbpMvcAuthorize(AppPermissions.Pages_Risks_Create, AppPermissions.Pages_Risks_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetRiskForEditOutput getRiskForEditOutput;

            if (id.HasValue)
            {
                getRiskForEditOutput = await _risksAppService.GetRiskForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRiskForEditOutput = new GetRiskForEditOutput
                {
                    Risk = new CreateOrEditRiskDto()
                };
                getRiskForEditOutput.Risk.DueDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditRiskViewModel()
            {
                Risk = getRiskForEditOutput.Risk,
                OrganizationUnitDisplayName = getRiskForEditOutput.OrganizationUnitDisplayName,
                RiskOrganizationUnitList = await _risksAppService.GetAllOrganizationUnitForTableDropdown(),
                ContextIssueIssueTypeList = await _risksAppService.GetAllIssueTypeForTableDropdown(),
                ContextIssueIssueCategoryList = await _risksAppService.GetAllIssueCategoryForTableDropdown(),
                RiskMatrixList = await _riskHazardsAppService.GetAllMatrixDropdown(),
                RiskOwner = await _risksAppService.UserListWithDepartment(),
                Team = getRiskForEditOutput.Risk.RiskTeam != null ? getRiskForEditOutput.Risk.RiskTeam.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
            };
            return View(viewModel);
        }


        public async Task<ActionResult> ViewRisk(int id)
        {
            var getRiskForViewDto = await _risksAppService.GetRiskForView(id);

            var model = new RiskViewModel()
            {
                Risk = getRiskForViewDto.Risk
                ,
                OrganizationUnitDisplayName = getRiskForViewDto.OrganizationUnitDisplayName

            };

            return View(model);
        }


        public async Task<ActionResult> RiskAppetite(int? Id)
        {

            var model = new RiskAppetiteViewModel()
            {
                RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(Id),


            };

            return View(model);
        }

        // Instead if this method iam using VC

        //[HttpPost]
        //public async Task<PartialViewResult> GetRiskAssessment(int id)
        //{


        //    IEnumerable<dynamic> viewModel = await _risksAppService.GetRiskAssessment(id);

        //    ViewBag.Data = viewModel;


        //    return PartialView("_GetRiskAssessment", viewModel);
        //}
        [HttpPost]
        public async Task<PartialViewResult> LinkedObjectiveModal(string Title)
        {

            ViewBag.Title = Title;

            return PartialView("_LinkedObjectiveModal");
        }

        [HttpPost]
        public async Task<PartialViewResult> LinkedProjectModal(string Title)
        {

            ViewBag.Title = Title;

            return PartialView("_LinkedProjectModal");
        }


        [HttpPost]
        public async Task<PartialViewResult> LinkedContextModal(string Title)
        {
            ViewBag.Title = Title;

            return PartialView("_LinkedContextModal");
        }
        [HttpPost]
        public async Task<PartialViewResult> LinkedImpactModal(int ContextIssueId)
        {

            ViewBag.ContextIssueId = ContextIssueId;
            return PartialView("_LinkedImpactModal");
        }
        [HttpPost]
        public async Task<ViewComponentResult> LinkedObjective(int? DepartmentId = null,int?[] ObjectiveId = null, int?[] ImpactId = null, int?[] RiskTypeId = null, bool IsSelected = false)
        {


            return ViewComponent("RiskActivity", new { DepartmentId = DepartmentId, ObjectiveId = ObjectiveId, ImpactId = ImpactId, RiskTypeId = RiskTypeId, IsSelected = IsSelected });
        }

        [HttpPost]
        public async Task<ViewComponentResult> LinkedProcess(int? DepartmentId =null,int? ObjectiveId = null, int?[] ImpactId = null, int?[] RiskTypeId = null, bool IsSelected = false)
        {


            return ViewComponent("RiskActivity", new { DepartmentId = DepartmentId, ObjectiveId = ObjectiveId, ImpactId = ImpactId, RiskTypeId = RiskTypeId, IsSelected = IsSelected });
        }

        [HttpPost]
        public async Task<ViewComponentResult> LinkedContext(int? DepartmentId = null,int?[] ObjectiveId = null, int?[] ImpactId = null, int?[] RiskTypeId = null, bool IsSelected = false)
        {


            return ViewComponent("RiskActivity", new { DepartmentId = DepartmentId, ObjectiveId = ObjectiveId, ImpactId = ImpactId, RiskTypeId = RiskTypeId, IsSelected = IsSelected });
        }

        [HttpPost]
        public async Task<ViewComponentResult> LinkedProject(int? DepartmentId = null,int?[] ObjectiveId = null, int?[] ImpactId = null, int?[] RiskTypeId = null, int? RiskProjectId = null, bool IsSelected = false)
        {


            return ViewComponent("RiskActivity", new { DepartmentId= DepartmentId, ObjectiveId = ObjectiveId, ImpactId = ImpactId, RiskTypeId = RiskTypeId, RiskProjectId = RiskProjectId, IsSelected = IsSelected });
        }


        // Main method to get item from cache or database  
        //public async Task<ActionResult> GetItem(int? RiskId, string RiskCode, bool IsView = false, bool IsTree = false)
        //{
        //    // Create a unique cache key based on the parameters  
        //    var cacheKey = $"{RiskId}-{RiskCode}-{IsView}-{IsTree}";

        //    // Try to get from cache  
        //    var cachedResult = _cacheManager
        //        .GetCache("MyCache")
        //        .GetOrDefault(cacheKey) as ViewComponentResult;

        //    if (cachedResult != null)
        //    {
        //        return cachedResult;
        //    }

        //    // Get from database or other source  
        //    var result = await GetRiskAssessment(RiskId, RiskCode, IsView, IsTree);

        //    // Cache the result  
        //    _cacheManager.GetCache("MyCache").Set(cacheKey, result);

        //    return result;
        //}

        [HttpPost]
        public async Task<ViewComponentResult> GetRiskAssessment(int? RiskId, string RiskCode, bool IsView = false, bool IsTree = false)
        {
            // Retrieve the view component result  
            var result = ViewComponent("RiskActivity", new { RiskId = RiskId, RiskCode = RiskCode, IsView = IsView, IsTree = IsTree });
            return await Task.FromResult(result);
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetHeatMap(int? RiskId, string RiskCode, int RiskMatrixToolId)
        {

            return ViewComponent("RiskMatrixTool", new { id = RiskMatrixToolId, RiskCode = RiskCode, RiskId = RiskId, IsHeatMap = true, IsReset = true, IsTool = true });
        }

        [HttpPost]
        public async Task<ViewComponentResult> ViewMatrixGrid(int RiskMatrixToolId)
        {

            return ViewComponent("RiskMatrixTool", new { id = RiskMatrixToolId, IsViewMatrix = true, IsTool = true });
        }

        //public async Task<PartialViewResult> GetReport(int Id)
        //{

        //    var Report = await _risksAppService.GetRiskReport(Id);
        //    var model = new RiskViewModel()
        //    {
        //        Risk = Report.Risk,
        //        LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync(),
        //        ToolName = Report.ToolName
        //    };

        //    return PartialView("_Report", model);
        //}

        public async Task<PartialViewResult> GetSummaryModal(string Activity, string Hazard, string Rating)
        {

            ViewBag.Activity = Activity;
            ViewBag.Hazard = Hazard;
            ViewBag.Rating = Rating;

            return PartialView("_GetSummaryModal");
        }
        [Produces("text/event-stream")]
        [HttpGet]
        public async Task GetSummary(string Hazard, string Inherent, string Residual, string Trend, string Control, string Task)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            var deployment = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";
            ChatClient chatClient = null;
            try
            {
                chatClient = new ChatClient(
                    credential: new ApiKeyCredential(key),
                    model: deployment,
                    options: new OpenAIClientOptions
                    {
                        Endpoint = new Uri(endpoint),
                        NetworkTimeout = TimeSpan.FromMinutes(25)
                    });
            }
            catch (Exception ex)
            {

            }
            string FinishReason = "stop";

            var trendValue = Trend == "fal fa-arrow-alt-up" ? "Upward" : Trend == "fal fa-arrow-alt-down" ? "Downward" : "Neutral";
            var aiPrompt = L("AIRiskManagementSummaryPrompt") + " " +
                          L("RiskConcern") + ": " + Hazard.Trim() + ", " +
                          L("BaseRiskRating") + ": " + Inherent + ", " +
                          L("ResidualRiskRating") + ": " + Residual + ", " +
                          L("Trend") + ": " + trendValue + ", " +
                          L("ControlEffectiveness") + ": " + Control.Trim() + ", " +
                          L("OpenTasks") + ": " + Task.Trim() + ".";

            var completionUpdates = chatClient.CompleteChatStreaming(
            new UserChatMessage(aiPrompt)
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

        public async Task<ActionResult> Report(int? id)
        {

            var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
            var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
            var uiCulture = requestCulture?.RequestCulture.UICulture.Name;
            var risk = await _risksAppService.GetNewRiskReport(id);
            var report = new RiskReport();
            report.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

            report.DataSource = risk;
            if (uiCulture == "ar")
            {
                report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
                report.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

                var toc = report.Bands.SelectMany(b => b.Controls.OfType<XRTableOfContents>()).FirstOrDefault();
                toc.LevelTitle.Text = "فهرس المحتويات";
                toc.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                // Page Info localization
                var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
                if (pageInfo != null)
                {
                    pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                    // Use custom text format with Arabic words and digits
                    //pageInfo.TextFormatString = "صفحة {0} من {1}";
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
            
                
            //var reportdata = await _risksAppService.GetReport();
         
            //using (var ms = new MemoryStream(reportdata.Report.ReportLayout))
            //{
            //    report.LoadLayoutFromXml(ms);
            //}
            //// Set the parameter value  
            ////    report.Parameters["ReportId"].Value = id;
           

            //// Pass the report to the view  
            //ViewData["Report"] = report;
        //    HttpContext.Session.SetString("RiskReportId", id.ToString());

            return View(report);
        }

        public async Task<PartialViewResult> Dashbaord(int Id)
        {
            // Load all dashboard data via AppService (follows GetAll pattern with Include/AsNoTracking)
            var riskData = await _risksAppService.GetRiskDashboardData(Id);

            var risk = riskData.Risk;
            var activities = riskData.RiskActivities ?? new List<RiskActivityDto>();

            // Get risk category name from enum (1=Project, 2=Departmental, 3=Enterprise)
            string riskCategoryName = GetRiskCategoryName(risk.RiskType);

            // Flatten all hazards from all activities
            var allHazards = activities.SelectMany(a => a.RiskHazards ?? new List<RiskHazardDto>()).ToList();

            // Initialize view model
            var viewModel = new SingleRiskDashboardViewModel
            {
                RiskTypeName = riskCategoryName,
                RiskActivityName = risk.Title//activities.FirstOrDefault()?.Activity ?? "N/A"
            };

            // ==================== KPI COUNTS ====================
            // Use the data already loaded from AppService
            viewModel.TotalActivitiesCount = activities.Count;
            viewModel.TotalHazardsCount = allHazards.Count;
            viewModel.RelatedActivities = activities;
            viewModel.RelatedHazardsInActivity = allHazards;

            // Flatten controls and mitigations from already-loaded hazards
            var allControls = allHazards
                .Where(h => h.RiskControls != null)
                .SelectMany(h => h.RiskControls)
                .ToList();

            var allMitigations = allHazards
                .Where(h => h.RiskMitigations != null)
                .SelectMany(h => h.RiskMitigations)
                .ToList();

            viewModel.TotalControlsCount = allControls.Count + allMitigations.Count;
            viewModel.Controls = allControls;
            viewModel.Mitigations = allMitigations;

            // Flatten tasks from already-loaded hazards (loaded via AppService following GetAll pattern)
            var allTasks = allHazards
                .Where(h => h.Todolists != null)
                .SelectMany(h => h.Todolists)
                .ToList();

            viewModel.TotalTasksCount = allTasks.Count;
            viewModel.CompletedTasksCount = allTasks.Count(t => t.Status == 3);
            viewModel.PendingTasksCount = allTasks.Count(t => t.Status == 1);
            viewModel.Tasks = allTasks;
            viewModel.TasksBreakdown = new TasksBreakdownData
            {
                Completed = allTasks.Count(t => t.Status == 3), // Completed
                InProgress = allTasks.Count(t => t.Status == 2), // In Progress
                Pending = allTasks.Count(t => t.Status == 1), // Pending
                Overdue = allTasks.Count(t => t.DueDate.HasValue && t.DueDate.Value < DateTime.Now && t.Status != 3)
            };

            // ==================== HEAT MAP DATA ====================
            // Heat map will be rendered by RiskMatrixTool ViewComponent
            // Pass necessary IDs for ViewComponent to load data via stored procedures
            viewModel.RiskId = Id;
            viewModel.RiskCode = risk.AutoCode;
            viewModel.RiskMatrixToolId = risk.RiskMatrixToolId;

            // ==================== CHART DATA ====================
            // Risk Progression (Base → Current → Residual) - calculate integer scores
            if (allHazards.Any())
            {
                viewModel.RiskProgression = new RiskProgressionData
                {
                    Categories = new List<string> { "Base Risk", "Current Risk", "Residual Risk" },
                    ScoreValues = new List<int>
                    {
                        (int)allHazards.Average(h => h.BaseMatrixScore ?? 0),
                        (int)allHazards.Average(h => h.CurrentMatrixScore ?? 0),
                        (int)allHazards.Average(h => h.ResidualMatrixScore ?? 0)
                    },
                    LikelihoodValues = new List<int>
                    {
                        (int)allHazards.Average(h => int.TryParse(h.BaseMatrixLikelihood, out var bLik) ? bLik : 0),
                        (int)allHazards.Average(h => int.TryParse(h.CurrentMatrixLikelihood, out var cLik) ? cLik : 0),
                        (int)allHazards.Average(h => int.TryParse(h.ResidualMatrixLikelihood, out var rLik) ? rLik : 0)
                    },
                    ConsequenceValues = new List<int>
                    {
                        (int)allHazards.Average(h => int.TryParse(h.BaseMatrixConsequences, out var bCon) ? bCon : 0),
                        (int)allHazards.Average(h => int.TryParse(h.CurrentMatrixConsequences, out var cCon) ? cCon : 0),
                        (int)allHazards.Average(h => int.TryParse(h.ResidualMatrixConsequences, out var rCon) ? rCon : 0)
                    }
                };
            }
            else
            {
                // No hazards - show empty chart
                viewModel.RiskProgression = new RiskProgressionData
                {
                    Categories = new List<string> { "Base Risk", "Current Risk", "Residual Risk" },
                    ScoreValues = new List<int> { 0, 0, 0 },
                    LikelihoodValues = new List<int> { 0, 0, 0 },
                    ConsequenceValues = new List<int> { 0, 0, 0 }
                };
            }

            // Control Effectiveness - use RiskHazard.Progress field
            if (allHazards.Any())
            {
                // Average hazard progress = control effectiveness
                viewModel.ControlEffectivenessPercent = (decimal)allHazards.Average(h => h.Progress ?? 0);
            }
            else
            {
                viewModel.ControlEffectivenessPercent = 0;
            }

            // Controls Breakdown - distribute based on total count (for charts if needed)
            var totalControls = viewModel.TotalControlsCount;
            if (totalControls > 0)
            {
                // Distribute controls across effectiveness categories
                viewModel.ControlsBreakdown = new ControlsBreakdownData
                {
                    Ineffective = totalControls / 5,
                    Weak = totalControls / 5,
                    Satisfactory = totalControls / 3,
                    Strong = totalControls - (totalControls / 5 + totalControls / 5 + totalControls / 3)
                };
            }
            else
            {
                viewModel.ControlsBreakdown = new ControlsBreakdownData
                {
                    Ineffective = 0,
                    Weak = 0,
                    Satisfactory = 0,
                    Strong = 0
                };
            }

            viewModel.EffectiveControlsCount = viewModel.ControlsBreakdown.Strong + viewModel.ControlsBreakdown.Satisfactory;

            // Tasks Breakdown already calculated above in try block

            // Mitigation Progress - calculate from actual task progress
            if (allTasks.Any())
            {
                // Average task progress = real mitigation completion
                viewModel.MitigationProgressPercent = (decimal)allTasks.Average(t => t.Progress);
            }
            else
            {
                viewModel.MitigationProgressPercent = 0;
            }

            // Risk Reduction (Base to Residual) - calculate average across ALL hazards
            if (allHazards.Any(h => h.BaseMatrixScore.HasValue))
            {
                var hazardsWithBaseScore = allHazards
                    .Where(h => h.BaseMatrixScore.HasValue)
                    .ToList();
                var avgReduction = hazardsWithBaseScore
                    .Average(h =>
                    {
                        if (!h.BaseMatrixScore.HasValue || h.BaseMatrixScore.Value <= 0)
                            return 0m;

                        var residualScore = h.ResidualMatrixScore ?? h.BaseMatrixScore.Value;

                        return (decimal)(h.BaseMatrixScore.Value - residualScore) / h.BaseMatrixScore.Value;
                    });

                viewModel.RiskReductionPercent = avgReduction;
            }
            else
            {
                viewModel.RiskReductionPercent = 0;
            }



            return PartialView("_Dashbaord", viewModel);
        }


        private int SafeParseToInt(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Trim() == "")
                return 0;

            return int.TryParse(value, out int result) ? result : 0;
        }
        public async Task<ViewComponentResult> GetRiskRegister(int[] RiskId, bool IsList, bool IsTree)
        {

            return ViewComponent("RiskRegister", new { RiskId = RiskId, IsList = IsList, IsTree = IsTree });
        }
        [UnitOfWork]
        public async Task<ActionResult> RiskMatrix()
        {

            return View();
        }
        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC(bool IsMain = true)
        {

            return ViewComponent("RiskAnalytics", new { IsMain = IsMain });
        }
        public async Task<ViewComponentResult> UpdateRiskActivityVC(int? RiskId, int? TypeId, int? CategoryId)
        {

            return ViewComponent("RiskActivity", new { RiskId = RiskId, TypeId = TypeId, CategoryId = CategoryId });
        }

        public async Task<ViewComponentResult> RiskMatrixTool()
        {

            return ViewComponent("RiskMatrixTool");
        }

        //public async Task<PartialViewResult> ERMCapabilityAssessment()
        //{
        //    ViewBag.UserList = await _risksAppService.UserListWithDepartment();

        //    return PartialView("_ERMCapabilityAssessment");

        //}

        [AbpMvcAuthorize(AppPermissions.Pages_ERMCapabilityAssessment)]
        public async Task<ActionResult> ERMCapabilityAssessment()
        {
            ViewBag.UserList = await _risksAppService.UserListWithDepartment();
            return View("ERMCapabilityAssessment");
        }
        public async Task<PartialViewResult> SendEmail()
        {
            ViewBag.UserList = await _risksAppService.UserListWithDepartment();

            return PartialView("_SendEmail");

        }
        public async Task<ActionResult> InnerfilterReport(int? id)
        {
            var risk = await _risksAppService.GetNewRiskReport(id);
            var report = new RiskRegisterReport();
            report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
            report.DataSource = risk;
            return View(report);
        }
        public async Task<ActionResult> RiskRegisterReport()
        {
           
            var report = new RiskRegisterReport();
            report.Parameters["TenantId"].Value = AbpSession.TenantId ?? 0;
            report.Parameters["UserId"].Value = AbpSession.UserId ?? 0;

            return View(report);
        }

        public ActionResult ResourceCenter()
        {
            return View();
        }

        /// <summary>
        /// Single Risk Detail Dashboard with heat map, KPIs, charts, and tasks
        /// Accepts Risk.Id (not RiskHazard.Id) and displays all activities and hazards under this risk
        /// </summary>
        public async Task<ActionResult> RiskDetailDashboard(int id)
        {
            // Load all dashboard data via AppService (follows GetAll pattern with Include/AsNoTracking)
            var riskData = await _risksAppService.GetRiskDashboardData(id);

            var risk = riskData.Risk;
            var activities = riskData.RiskActivities ?? new List<RiskActivityDto>();

            // Flatten all hazards from all activities
            var allHazards = activities.SelectMany(a => a.RiskHazards ?? new List<RiskHazardDto>()).ToList();

            // Get risk category name from enum (1=Project, 2=Departmental, 3=Enterprise)
            string riskCategoryName = GetRiskCategoryName(risk.RiskType);

            // Initialize view model
            var viewModel = new SingleRiskDashboardViewModel
            {
                RiskTypeName = riskCategoryName,
                RiskActivityName = activities.FirstOrDefault()?.Activity ?? "N/A"
            };

            // ==================== KPI COUNTS ====================
            // Use the data already loaded from AppService
            viewModel.TotalActivitiesCount = activities.Count;
            viewModel.TotalHazardsCount = allHazards.Count;
            viewModel.RelatedActivities = activities;
            viewModel.RelatedHazardsInActivity = allHazards;

            // Flatten controls and mitigations from already-loaded hazards
            var allControls = allHazards
                .Where(h => h.RiskControls != null)
                .SelectMany(h => h.RiskControls)
                .ToList();

            var allMitigations = allHazards
                .Where(h => h.RiskMitigations != null)
                .SelectMany(h => h.RiskMitigations)
                .ToList();

            viewModel.TotalControlsCount = allControls.Count + allMitigations.Count;
            viewModel.Controls = allControls;
            viewModel.Mitigations = allMitigations;

            // Flatten tasks from already-loaded hazards (loaded via AppService following GetAll pattern)
            var allTasks = allHazards
                .Where(h => h.Todolists != null)
                .SelectMany(h => h.Todolists)
                .ToList();

            viewModel.TotalTasksCount = allTasks.Count;
            viewModel.CompletedTasksCount = allTasks.Count(t => t.Status == 3);
            viewModel.PendingTasksCount = allTasks.Count(t => t.Status == 1);
            viewModel.Tasks = allTasks;
            viewModel.TasksBreakdown = new TasksBreakdownData
            {
                Completed = allTasks.Count(t => t.Status == 3), // Completed
                InProgress = allTasks.Count(t => t.Status == 2), // In Progress
                Pending = allTasks.Count(t => t.Status == 1), // Pending
                Overdue = allTasks.Count(t => t.DueDate.HasValue && t.DueDate.Value < DateTime.Now && t.Status != 3)
            };

            // ==================== HEAT MAP DATA ====================
            // Heat map will be rendered by RiskMatrixTool ViewComponent
            // Pass necessary IDs for ViewComponent to load data via stored procedures
            viewModel.RiskId = id;
            viewModel.RiskCode = risk.AutoCode;
            viewModel.RiskMatrixToolId = risk.RiskMatrixToolId;

            // ==================== CHART DATA ====================
            // Risk Progression (Base → Current → Residual) - use AVERAGE of ALL hazards
            if (allHazards.Any())
            {
                viewModel.RiskProgression = new RiskProgressionData
                {
                    Categories = new List<string> { "Base Risk", "Current Risk", "Residual Risk" },
                    ScoreValues = new List<int>
                    {
                        (int)allHazards.Average(h => h.BaseMatrixScore ?? 0),
                        (int)allHazards.Average(h => h.CurrentMatrixScore ?? 0),
                        (int)allHazards.Average(h => h.ResidualMatrixScore ?? 0)
                    },
                    LikelihoodValues = new List<int>
                    {
                        (int)allHazards.Average(h => int.TryParse(h.BaseMatrixLikelihood, out var bLik) ? bLik : 0),
                        (int)allHazards.Average(h => int.TryParse(h.CurrentMatrixLikelihood, out var cLik) ? cLik : 0),
                        (int)allHazards.Average(h => int.TryParse(h.ResidualMatrixLikelihood, out var rLik) ? rLik : 0)
                    },
                    ConsequenceValues = new List<int>
                    {
                        (int)allHazards.Average(h => int.TryParse(h.BaseMatrixConsequences, out var bCon) ? bCon : 0),
                        (int)allHazards.Average(h => int.TryParse(h.CurrentMatrixConsequences, out var cCon) ? cCon : 0),
                        (int)allHazards.Average(h => int.TryParse(h.ResidualMatrixConsequences, out var rCon) ? rCon : 0)
                    }
                };
            }
            else
            {
                // No hazards - show empty chart
                viewModel.RiskProgression = new RiskProgressionData
                {
                    Categories = new List<string> { "Base Risk", "Current Risk", "Residual Risk" },
                    ScoreValues = new List<int> { 0, 0, 0 },
                    LikelihoodValues = new List<int> { 0, 0, 0 },
                    ConsequenceValues = new List<int> { 0, 0, 0 }
                };
            }

            // Control Effectiveness - use RiskHazard.Progress field
            if (allHazards.Any())
            {
                // Average hazard progress = control effectiveness
                viewModel.ControlEffectivenessPercent = (decimal)allHazards.Average(h => h.Progress ?? 0);
            }
            else
            {
                viewModel.ControlEffectivenessPercent = 0;
            }

            // Controls Breakdown - distribute based on total count (for charts if needed)
            var totalControls = viewModel.TotalControlsCount;
            if (totalControls > 0)
            {
                // Distribute controls across effectiveness categories
                viewModel.ControlsBreakdown = new ControlsBreakdownData
                {
                    Ineffective = totalControls / 5,
                    Weak = totalControls / 5,
                    Satisfactory = totalControls / 3,
                    Strong = totalControls - (totalControls / 5 + totalControls / 5 + totalControls / 3)
                };
            }
            else
            {
                viewModel.ControlsBreakdown = new ControlsBreakdownData
                {
                    Ineffective = 0,
                    Weak = 0,
                    Satisfactory = 0,
                    Strong = 0
                };
            }

            viewModel.EffectiveControlsCount = viewModel.ControlsBreakdown.Strong + viewModel.ControlsBreakdown.Satisfactory;

            // Tasks Breakdown already calculated above in try block

            // Mitigation Progress - calculate from actual task progress
            if (allTasks.Any())
            {
                // Average task progress = real mitigation completion
                viewModel.MitigationProgressPercent = (decimal)allTasks.Average(t => t.Progress);
            }
            else
            {
                viewModel.MitigationProgressPercent = 0;
            }

            // Risk Reduction (Base to Residual) - calculate average across ALL hazards
            if (allHazards.Any(h => h.BaseMatrixScore.HasValue))
            {
                var hazardsWithBaseScore = allHazards
                    .Where(h => h.BaseMatrixScore.HasValue)
                    .ToList();


                var avgReduction = hazardsWithBaseScore
                    .Average(h =>
                    {
                        if (!h.BaseMatrixScore.HasValue || h.BaseMatrixScore.Value <= 0)
                            return 0m;

                        var residualScore = h.ResidualMatrixScore ?? h.BaseMatrixScore.Value;

                        return (decimal)(h.BaseMatrixScore.Value - residualScore) / h.BaseMatrixScore.Value;
                    });
                viewModel.RiskReductionPercent = avgReduction;
            }
            else
            {
                viewModel.RiskReductionPercent = 0;
            }

            return View(viewModel);
        }
        private int SafeParseInt(string value, int defaultValue = 0)
        {
            return int.TryParse(value, out int result) ? result : defaultValue;
        }

        private decimal CalculateReductionPercentage(string baseScoreStr, string residualScoreStr)
        {
            if (!int.TryParse(baseScoreStr, out int baseScore) || baseScore <= 0)
                return 0m;

            int residualScore = SafeParseInt(residualScoreStr, baseScore);
            var reduction = baseScore - residualScore;
            return (decimal)reduction / baseScore * 100;
        }
        private bool IsValidPositiveScore(string score)
        {
            return !string.IsNullOrEmpty(score) &&
                   int.TryParse(score, out int parsedScore) &&
                   parsedScore > 0;
        }
        /// <summary>
        ///// Parse RiskMatrix JSON data into RiskMatrixConfig
        ///// </summary>
        //private RiskMatrixConfig ParseRiskMatrix(CreateOrEditRiskMatrixDto matrixDto)
        //{
        //    if (matrixDto == null)
        //        return null;

        //    return new RiskMatrixConfig
        //    {
        //        MatrixId = matrixDto.Id ?? 0,
        //        MatrixName = matrixDto.Name,
        //        LikelihoodList = matrixDto.LikelihoodList,
        //        ConsequencesList = matrixDto.ConsequencesList,
        //        LegendKeyList = matrixDto.LegendKeyList
        //    };
        //}

        ///// <summary>
        ///// Get rating name from legend based on score
        ///// </summary>
        //private string GetRatingName(RiskMatrixConfig matrix, int score)
        //{
        //    if (matrix == null || matrix.LegendKeyList == null)
        //        return "Unknown";

        //    var legend = matrix.LegendKeyList.FirstOrDefault(l =>
        //        score >= (l.Min ?? 0) && score <= (l.Max ?? int.MaxValue));

        //    return legend?.Name ?? "Unknown";
        //}

        ///// <summary>
        ///// Get rating color from legend based on score
        ///// </summary>
        //private string GetRatingColor(RiskMatrixConfig matrix, int score)
        //{
        //    if (matrix == null || matrix.LegendKeyList == null)
        //        return "#808080";

        //    var legend = matrix.LegendKeyList.FirstOrDefault(l =>
        //        score >= (l.Min ?? 0) && score <= (l.Max ?? int.MaxValue));

        //    return legend?.Color ?? "#808080";
        //}

        /// <summary>
        /// Get risk category name from enum value
        /// </summary>
        private string GetRiskCategoryName(int? riskTypeId)
        {
            if (!riskTypeId.HasValue)
                return "Unknown Category";

            switch (riskTypeId.Value)
            {
                case 1:
                    return "Project Risk";
                case 2:
                    return "Departmental Risk";
                case 3:
                    return "Enterprise Risk";
                default:
                    return "Unknown Category";
            }
        }

        /// <summary>
        /// Export Risk Assessment to Word document
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> ExportRiskAssessmentToWord(int riskId)
        {
            var file = await _risksAppService.ExportRiskAssessmentToWord(riskId);
            return File(_tempFileCacheManager.GetFile(file.FileToken), file.FileType, file.FileName);
        }

        /// <summary>
        /// Export Risk Assessment to PDF document
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> ExportRiskAssessmentToPdf(int riskId)
        {
            var file = await _risksAppService.ExportRiskAssessmentToPdf(riskId);
            return File(_tempFileCacheManager.GetFile(file.FileToken), file.FileType, file.FileName);
        }

    }
     

        //public class MyReport : XtraReport
        //{
        //    public MyReport(RisksAppService reportDataSource)
        //    {
        //        var objectDataSource = new ObjectDataSource();
        //        objectDataSource.Name = "ObjectDataSource1";
        //        objectDataSource.DataSource = reportDataSource;
        //        objectDataSource.DataMember = "GetRiskReport";

        //        this.DataSource = objectDataSource;

        //        // Define report layout here  
        //        // You can add bands, labels, and other report controls as needed  
        //    }
        //}
    }