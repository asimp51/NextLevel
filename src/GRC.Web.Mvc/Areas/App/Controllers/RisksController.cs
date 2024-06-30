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

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Risks)]
    public class RisksController : GRCControllerBase
    {
        private readonly IRisksAppService _risksAppService;
        private readonly IRiskHazardsAppService _riskHazardsAppService;
        private readonly IPerRequestSessionCache _sessionCache;
        private readonly IRiskTypesAppService _riskTypesAppService;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IConfigurationRoot _appConfiguration;

        public RisksController(IAppConfigurationAccessor configurationAccessor,IUnitOfWorkManager unitOfWorkManager,IRiskTypesAppService riskTypesAppService,IPerRequestSessionCache sessionCache,IRisksAppService risksAppService, IRiskHazardsAppService riskHazardsAppService)
        {
            _risksAppService = risksAppService;
            _riskHazardsAppService = riskHazardsAppService;
            _sessionCache = sessionCache;
            _riskTypesAppService = riskTypesAppService;
            _unitOfWorkManager = unitOfWorkManager;
            _appConfiguration = configurationAccessor.Configuration;

        }

        public ActionResult Index()
        {
            var model = new RisksViewModel
			{
				FilterText = ""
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

				if (id.HasValue){
					getRiskForEditOutput = await _risksAppService.GetRiskForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getRiskForEditOutput = new GetRiskForEditOutput{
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
                RiskOwner = await _risksAppService.UserListWithDepartment()
                };

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewRisk(int id)
        {
			var getRiskForViewDto = await _risksAppService.GetRiskForView(id);

            var model = new RiskViewModel()
            {
                Risk = getRiskForViewDto.Risk
                , OrganizationUnitDisplayName = getRiskForViewDto.OrganizationUnitDisplayName 

            };

            return View(model);
        }


        public async Task<ActionResult> RiskAppetite()
        {

            var model = new RiskAppetiteViewModel()
            {
                RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(),
                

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
        public async Task<ViewComponentResult> LinkedObjective(int?[] ObjectiveId=null, int?[] ImpactId=null, int?[]RiskTypeId = null, bool IsSelected=false)
        {


            return ViewComponent("RiskActivity", new { ObjectiveId = ObjectiveId, ImpactId = ImpactId, RiskTypeId = RiskTypeId,  IsSelected = IsSelected });
        }

        [HttpPost]
        public async Task<ViewComponentResult> LinkedContext(int?[] ObjectiveId = null, int?[] ImpactId = null, int?[] RiskTypeId = null, bool IsSelected = false)
        {


            return ViewComponent("RiskActivity", new { ObjectiveId = ObjectiveId, ImpactId = ImpactId, RiskTypeId = RiskTypeId, IsSelected = IsSelected });
        }

        [HttpPost]
        public async Task<ViewComponentResult> LinkedProject(int?[] ObjectiveId = null, int?[] ImpactId = null, int?[] RiskTypeId = null, int? RiskProjectId = null, bool IsSelected = false)
        {


            return ViewComponent("RiskActivity", new { ObjectiveId = ObjectiveId, ImpactId = ImpactId, RiskTypeId = RiskTypeId, RiskProjectId = RiskProjectId, IsSelected = IsSelected });
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetRiskAssessment(int? RiskId,string RiskCode,bool IsView = false, bool IsTree=false)
        {

            return ViewComponent("RiskActivity", new { RiskId = RiskId, RiskCode=RiskCode, IsView = IsView, IsTree = IsTree });
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetHeatMap(int? RiskId, string RiskCode, int RiskMatrixToolId)
        {

            return ViewComponent("RiskMatrixTool", new { id = RiskMatrixToolId, RiskCode = RiskCode, RiskId = RiskId, IsHeatMap=true , IsReset =true, IsTool =true});
        }

        [HttpPost]
        public async Task<ViewComponentResult> ViewMatrixGrid(int RiskMatrixToolId)
        {

            return ViewComponent("RiskMatrixTool", new { id = RiskMatrixToolId, IsViewMatrix = true, IsTool =true});
        }

        public async Task<PartialViewResult> GetReport(int Id)
        {

            var Report = await _risksAppService.GetRiskReport(Id);
            var model = new RiskViewModel()
            {
                Risks = Report.Risks,
                LoginInformations= await _sessionCache.GetCurrentLoginInformationsAsync(),
                ToolName=Report.ToolName
            };
            
            return PartialView("_Report", model);
        }

        public async Task<PartialViewResult> GetSummaryModal(string Activity, string Hazard,string Rating)
        {

            ViewBag.Activity = Activity;
            ViewBag.Hazard = Hazard;
            ViewBag.Rating = Rating;

            return PartialView("_GetSummaryModal");
        }
        public async Task GetSummary(string Hazard, string Inherent, string Residual, string Trend,string Control, string Task)
        {

            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");



            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            OpenAIClient client = null;

            try
            {
                client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                Messages =
                {
                  new ChatMessage(ChatRole.User, "Write a brief 'Management Summary' (maximum 5-6 lines) along with some recommendations about the following risk: Risk Concern: "+ Hazard.Trim() +", Base Risk Rating: "+ Inherent +",Residual Risk Rating: "+ Residual+" ,Trend: "+ (Trend=="fal fa-arrow-alt-up" ? "Upward" :Trend=="fal fa-arrow-alt-down" ? "Downward" : "Neutral")+",Control Effectiveness: "+Control.Trim() +",Open Tasks: "+Task.Trim() +"")
                },
                MaxTokens = 250,
                Temperature = (float)0.7,

                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0,
                
            };

            await foreach (StreamingChatCompletionsUpdate chatUpdate in client.GetChatCompletionsStreaming(chatCompletionsOptions))
            {
                if (chatUpdate.Role.HasValue)
                {
                 //   await Response.WriteAsync($"data: {chatUpdate.Role.Value.ToString().ToUpperInvariant()}: \n\n");
                }
                if (!string.IsNullOrEmpty(chatUpdate.ContentUpdate))
                {
                    await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");
                    await response.Body.FlushAsync();


                }
                else if (chatUpdate.FinishReason != null && (chatUpdate.FinishReason.Value == "stop" || chatUpdate.FinishReason.Value == "length"))
                {
                    await response.WriteAsync($"data: {chatUpdate.FinishReason.Value}C\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();
                }
                //  await response.CompleteAsync();

                //else if (chatUpdate.Role == null && chatUpdate.Id != "" && chatUpdate.ContentUpdate == null)
                //{
                //    await response.WriteAsync($"data: finished");
                //    Console.Write("finished");
                //    await response.Body.FlushAsync();

                //    //  await response.CompleteAsync();
                //}


            }
            //await response.CompleteAsync();

            //    Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            //    var result = response.Value.Choices[0].Message.Content;


            //  return Json(string.Join("\n", result));
        }



        public async Task<PartialViewResult> Dashbaord(int Id)
        {

            var Report = await _risksAppService.GetRiskReport(Id);
            var model = new RiskViewModel()
            {
                Risks = Report.Risks,
                LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync(),
                ToolName = Report.ToolName
            };

            return PartialView("_Dashbaord", model);
        }
        public async Task<ViewComponentResult> GetRiskRegister(int[] RiskId,bool IsList, bool IsTree)
        {

            return ViewComponent("RiskRegister", new { RiskId = RiskId, IsList = IsList , IsTree = IsTree });
        }
        [UnitOfWork]
        public async Task<ActionResult> RiskMatrix()
        {

            return View();
        }
        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC(bool IsMain=true)
        {

            return ViewComponent("RiskAnalytics", new { IsMain = IsMain });
        }
        public async Task<ViewComponentResult> UpdateRiskActivityVC(int? RiskId,int? TypeId, int? CategoryId)
        {

            return ViewComponent("RiskActivity",new{ RiskId= RiskId , TypeId = TypeId , CategoryId = CategoryId });
        }

        public async Task<ViewComponentResult> RiskMatrixTool()
        {

            return ViewComponent("RiskMatrixTool");
        }

       
    }
}