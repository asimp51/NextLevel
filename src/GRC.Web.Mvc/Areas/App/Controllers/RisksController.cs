using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Risks;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Uow;
using System.Collections.Generic;
using GRC.Web.Areas.App.Models.RiskHazards;
using GRC.Web.Session;
using Azure.AI.OpenAI;
using Azure;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using Microsoft.AspNetCore.Http;
using DevExpress.DashboardWeb;
using OpenAI.Chat;
using System.ClientModel;
using DevExpress.XtraReports.UI;
using DevExpress.DataAccess.ObjectBinding;
using System.ComponentModel;
using DevExpress.XtraReports.Web.ReportDesigner.Native;
using DevExpress.ReportServer.ServiceModel.DataContracts;
using System.IO;
using DevExpress.XtraCharts;
using System.Linq;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Inspection.Dtos;
using Abp.Runtime.Caching;
using DocumentFormat.OpenXml.Office2010.Excel;
using Stripe;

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
            var risk = await _risksAppService.GetNewRiskReport(id);
            //var reportdata = await _risksAppService.GetReport();
            var report = new RiskReport();
            //using (var ms = new MemoryStream(reportdata.Report.ReportLayout))
            //{
            //    report.LoadLayoutFromXml(ms);
            //}
            //// Set the parameter value  
            ////    report.Parameters["ReportId"].Value = id;
            report.DataSource = risk;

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