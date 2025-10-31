using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Runtime.Caching;
using Azure;
using Azure.AI.OpenAI;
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

        public RisksController(ICacheManager cacheManager,IAppConfigurationAccessor configurationAccessor, IRiskTypesAppService riskTypesAppService, IPerRequestSessionCache sessionCache, IRisksAppService risksAppService, IRiskHazardsAppService riskHazardsAppService)
        {
            _risksAppService = risksAppService;
            _riskHazardsAppService = riskHazardsAppService;
            _appConfiguration = configurationAccessor.Configuration;
            _cacheManager = cacheManager;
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
        public async Task GetSummary(string Hazard, string Inherent, string Residual, string Trend, string Control, string Task)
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

            ResultCollection<StreamingChatCompletionUpdate> completionUpdates = chatClient.CompleteChatStreaming(

            new UserChatMessage("Write a brief 'Management Summary' (maximum 5-6 lines) along with some recommendations about the following risk: Risk Concern: " + Hazard.Trim() + ", Base Risk Rating: " + Inherent + ",Residual Risk Rating: " + Residual + " ,Trend: " + (Trend == "fal fa-arrow-alt-up" ? "Upward" : Trend == "fal fa-arrow-alt-down" ? "Downward" : "Neutral") + ",Control Effectiveness: " + Control.Trim() + ",Open Tasks: " + Task.Trim() + ".")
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

            var Report = await _risksAppService.GetRiskReport(Id);
            var model = new RiskViewModel()
            {
                Risk = Report.Risk,
              //  LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync(),
                ToolName = Report.ToolName
            };

            return PartialView("_Dashbaord", model);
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