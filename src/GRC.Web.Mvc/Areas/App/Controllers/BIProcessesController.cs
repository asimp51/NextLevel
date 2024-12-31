using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BIProcesses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.BCM;
using GRC.BCM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Azure.AI.OpenAI;
using Azure;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.BIDepartments;
using Microsoft.AspNetCore.Http;
using OpenAI.Chat;
using System.ClientModel;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BIProcesses)]
    public class BIProcessesController : GRCControllerBase
    {
        private readonly IBIProcessesAppService _biProcessesAppService;
        private readonly IConfigurationRoot _appConfiguration;


        public BIProcessesController(IAppConfigurationAccessor configurationAccessor, IBIProcessesAppService biProcessesAppService)
        {
            _biProcessesAppService = biProcessesAppService;
            _appConfiguration = configurationAccessor.Configuration;

        }

        public ActionResult Index()
        {
            var model = new BIProcessesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        //public async Task<PartialViewResult> CreateOrEditModal(int? id)
        //{
        //    GetBIProcessForEditOutput getBIProcessForEditOutput;

        //    if (id.HasValue)
        //    {
        //        getBIProcessForEditOutput = await _biProcessesAppService.GetBIProcessForEdit(new EntityDto { Id = (int)id });
        //    }
        //    else
        //    {
        //        getBIProcessForEditOutput = new GetBIProcessForEditOutput
        //        {
        //            BIProcess = new CreateOrEditBIProcessDto()
        //        };
        //    }

        //    var viewModel = new CreateOrEditBIProcessModalViewModel()
        //    {
        //        BIProcess = getBIProcessForEditOutput.BIProcess,
        //        BIDepartmentDepartment = getBIProcessForEditOutput.BIDepartmentDepartment,
        //        BIProcessBIDepartmentList = await _biProcessesAppService.GetAllBIDepartmentForTableDropdown(),

        //    };

        //    return PartialView("_CreateOrEditModal", viewModel);
        //}
        public async Task<PartialViewResult> CreateOrEditModal(int? id, string Activityname, int? rId)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;
            if (id.HasValue)
            {
                getBIProcessForEditOutput = await _biProcessesAppService.GetAllBIProcess(new EntityDto { Id = (int)id });
            }
            else
            {
                getBIProcessForEditOutput = new GetBIProcessForEditOutput
                {
                    BIProcess = new CreateOrEditBIProcessDto()
                };
            }

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcess = getBIProcessForEditOutput.BIProcess,
                BIDepartmentDepartment = getBIProcessForEditOutput.BIDepartmentDepartment,
                BIProcessBIDepartmentList = await _biProcessesAppService.GetAllBIDepartmentForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }



        //public async Task<PartialViewResult> RiskPartial(int id)
        //{
        //    GetRiskHazardForEditOutput getRiskHazardForEditOutput;
        //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskHazardForView(id);

        //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
        //    {
        //        RiskHazard = getRiskHazardForEditOutput.RiskHazard,
        //        RiskImpactTitle = getRiskHazardForEditOutput.RiskImpactTitle,
        //        RiskTypeTitle = getRiskHazardForEditOutput.RiskTypeTitle,
        //        //RiskActivityActivity = getRiskHazardForEditOutput.RiskActivityActivity,
        //        EstimatedLossValueList = await _riskHazardsAppService.GetAllEstimatedLossValueForTableDropdown(),
        //        RiskHazardRiskImpactList = await _riskHazardsAppService.GetAllRiskImpactForTableDropdown(),
        //        RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(getRiskHazardForEditOutput.RiskHazard.RiskActivityId),
        //        Participant = await _riskHazardsAppService.UserListWithDepartment(),

        //    };
        //    //ViewBag.Users = new MultiSelectList(await _riskHazardsAppService.UserListWithDepartment(), "Id", "FullName", getRiskHazardForEditOutput.RiskHazard.MemberedParticipant.ToArray(), "Department");

        //    return PartialView("_RiskPartial", viewModel);
        //}

        //public async Task<PartialViewResult> UpdateModal(int id)
        //{
        //    GetRiskHazardForEditOutput getRiskHazardForEditOutput;
        //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskHazardForView(id);

        //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
        //    {
        //        RiskHazard = getRiskHazardForEditOutput.RiskHazard,
        //        RiskImpactTitle = getRiskHazardForEditOutput.RiskImpactTitle,
        //        RiskTypeTitle = getRiskHazardForEditOutput.RiskTypeTitle,
        //        //RiskActivityActivity = getRiskHazardForEditOutput.RiskActivityActivity,
        //        //  EstimatedLossValueList = await _riskHazardsAppService.GetAllEstimatedLossValueForTableDropdown(),

        //        RiskHazardRiskImpactList = await _riskHazardsAppService.GetAllRiskImpactForTableDropdown(),
        //        RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(getRiskHazardForEditOutput.RiskHazard.RiskActivityId),
        //        Participant = await _riskHazardsAppService.UserListWithDepartment(),

        //    };
        //    //ViewBag.Users = new MultiSelectList(await _riskHazardsAppService.UserListWithDepartment(), "Id", "FullName", getRiskHazardForEditOutput.RiskHazard.MemberedParticipant.ToArray(), "Department");

        //    return PartialView("UpdateModal", viewModel);
        //}


        public async Task<PartialViewResult> AddOrEdit(int? id, string Activityname, int? riskTypeId)
        {
            GetBIProcessForEditOutput getBIProcessForEditOutput;
           
                getBIProcessForEditOutput = await _biProcessesAppService.GetAllBIProcess(new EntityDto { Id = (int)id });

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcesses = getBIProcessForEditOutput.BIProcesses,
                BIDepartmentDepartment = getBIProcessForEditOutput.BIDepartmentDepartment,
                RiskActivityId = id,
                RiskActivityActivity = Activityname,
            };
            

            return PartialView("AddOrEdit", viewModel);
        }
        public async Task GetSuggestions(string Activityname)
        {
            var response = Response;
            response.Headers.Add("Content-Type", "text/event-stream");
            var RiskHazards = new List<CreateOrEditRiskHazardDto>();
            List<string> apiresult = new List<string>();
            //if (RiskTypeId == 3)
            //{
            //    var RiskTypeData = await _riskTypeExamplesAppService.GetRiskTypeExampleForView(Activityname);
            //   foreach(var itm in RiskTypeData.RiskTypeExample)
            //    {
            //        var RiskHazard = new CreateOrEditRiskHazardDto
            //        {
            //            Description = itm.Example
            //        };

            //        RiskHazards.Add(RiskHazard);
            //    }
            // //   RiskHazards.Sort();

            //}
            //else if (RiskTypeId == 1)
            //{
            //    var RiskTypeData = await _projectRisksAppService.GetProjectRiskForView(Activityname);
            //    foreach (var itm in RiskTypeData.ProjectRisk)
            //    {
            //        var RiskHazard = new CreateOrEditRiskHazardDto
            //        {
            //            Description = itm.Title
            //        };

            //        RiskHazards.Add(RiskHazard);
            //    }
            //}
            //else
            //{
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
            //  System messages represent instructions or other guidance about how the assistant should behave
            new SystemChatMessage("You are a highly skilled enterprise risk management specialist, adept in analyzing and identifying critical risks using a variety of assessment models and methodologies. When responding to queries about critical risk identification, you should provide a clear and concise list of up to eight critical risks without using bullet points or asterisks."),
            // User messages represent user input, whether historical or the most recen tinput
            new UserChatMessage("Please identify in a list format upto 8 most critical risks associated with 'Fabrication of Boiler'"),
            // Assistant messages in a request represent conversation history for responses
            new AssistantChatMessage("1.Material Quality Risks: The risk that materials used in the fabrication are substandard or defective, leading to potential failure or reduced lifespan of the boiler"),
            new UserChatMessage("Please identify in a number list format upto 8 most critical risks associated with " + Activityname + ".")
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
    }
}
