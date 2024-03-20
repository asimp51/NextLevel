using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RiskHazards;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;
using System.Linq;
using GRC.Authorization.Users;
using Microsoft.AspNetCore.Mvc.Rendering;
//using OpenAI;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Text.RegularExpressions;
using Azure.AI.OpenAI;
using Azure;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using NuGet.Packaging;
using DevExpress.CodeParser;
using DevExpress.Data.WizardFramework;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Vml.Office;
using StackExchange.Redis;
using static DevExpress.CodeParser.CodeStyle.Formatting.Rules.Spacing.Parentheses;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class RiskHazardsController : GRCControllerBase
    {
        private readonly IRiskHazardsAppService _riskHazardsAppService;
		private readonly IRepository<User, long> _userRepository;

		private readonly IRiskMatrixesAppService _riskMatrixesAppService;
        private readonly IRiskAppetitesAppService _riskAppetitesAppService;
        private readonly IRiskTypeExamplesAppService _riskTypeExamplesAppService;
        private readonly IProjectRisksAppService _projectRisksAppService;
        private readonly IConfigurationRoot _appConfiguration;

        public RiskHazardsController(IAppConfigurationAccessor configurationAccessor, IProjectRisksAppService projectRisksAppService,IRiskTypeExamplesAppService riskTypeExamplesAppService ,IRiskAppetitesAppService riskAppetitesAppService,IRiskMatrixesAppService riskMatrixesAppService, IRepository<User, long> userRepository,IRiskHazardsAppService riskHazardsAppService)
        {
            _riskHazardsAppService = riskHazardsAppService;
			_userRepository = userRepository;
			_riskMatrixesAppService = riskMatrixesAppService;
            _riskAppetitesAppService = riskAppetitesAppService;
            _riskTypeExamplesAppService = riskTypeExamplesAppService;
            _projectRisksAppService = projectRisksAppService;
            _appConfiguration = configurationAccessor.Configuration;
        }

        public ActionResult Index()
        {
            var model = new RiskHazardsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

        public async Task<PartialViewResult> RiskChangeReason(int id)
        {
            ViewBag.Id = id;
            ViewBag.ChangeReasonList = await _riskHazardsAppService.GetAllChangeReason();
            return PartialView("_RiskChangeReason");
        }
        public async Task<PartialViewResult> CreateOrEditModal(int? id, string Activityname)
			{
				GetRiskHazardForEditOutput getRiskHazardForEditOutput;
			//List<User> Participants = null;
			//Participants = _userRepository.GetAllList();

			if (id.HasValue){
					getRiskHazardForEditOutput = await _riskHazardsAppService.GetAllRiskHazard(new EntityDto { Id = (int) id });
				}
				else {
					getRiskHazardForEditOutput = new GetRiskHazardForEditOutput{
						RiskHazard = new CreateOrEditRiskHazardDto()
					};
				}

				var viewModel = new CreateOrEditRiskHazardModalViewModel()
				{
					RiskHazard = getRiskHazardForEditOutput.RiskHazard,
					RiskHazards = getRiskHazardForEditOutput.RiskHazards,
					RiskImpactTitle = getRiskHazardForEditOutput.RiskImpactTitle,
					RiskTypeTitle = getRiskHazardForEditOutput.RiskTypeTitle,
					//RiskActivityActivity = getRiskHazardForEditOutput.RiskActivityActivity,
					RiskHazardRiskImpactList = await _riskHazardsAppService.GetAllRiskImpactForTableDropdown(),
					RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(),
					Participant = await _riskHazardsAppService.UserListWithDepartment(),
					RiskActivityActivity = Activityname

				};
			//ViewBag.Users = new MultiSelectList(await _riskHazardsAppService.UserListWithDepartment(), "Id", "FullName", getRiskHazardForEditOutput.RiskHazard.MemberedParticipant.ToArray(), "Department");

			return PartialView("_CreateOrEditModal", viewModel);
			}


		public async Task<PartialViewResult> AddOrEdit(int? id, string Activityname,int? riskTypeId)
		{
			GetRiskHazardForEditOutput getRiskHazardForEditOutput;

			//if (id.HasValue)
			//{
				getRiskHazardForEditOutput = await _riskHazardsAppService.GetAllRiskHazard(new EntityDto { Id = (int)id });
			//}
			//else
			//{
			//	getRiskHazardForEditOutput = new GetRiskHazardForEditOutput
			//	{
			//		RiskHazard = new CreateOrEditRiskHazardDto()
			//	};
			//	}

			var viewModel = new CreateOrEditRiskHazardModalViewModel()
			{
				RiskHazards = getRiskHazardForEditOutput.RiskHazards,
				RiskActivityId = id,
				RiskActivityActivity = Activityname,
                RiskTypeId = riskTypeId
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
                string endpoint = _appConfiguration["AzureOpenAI:EndPoint"] ;
                string key = _appConfiguration["AzureOpenAI:Key"];
                OpenAIClient client=null;

                try
                {
                     client = new OpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
                }
                 catch(Exception ex)
                {

                }
                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                    Messages =
                {
                  new ChatMessage(ChatRole.System, "assistant is an enterprise risk management specialist familiar with all risk assessment models and methodologies."),
                    new ChatMessage(ChatRole.User, "When asked about critical risk identification, answer in a comprehensive and concise manner in a list format of up to 8 items. Do not use *"),

                        new ChatMessage(ChatRole.User, "Identify most critical risks related to " + Activityname + "."),
                },
                    MaxTokens = 400,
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
                else if (chatUpdate.FinishReason != null && chatUpdate.FinishReason.Value == "stop")
                {
                    await response.WriteAsync($"data: {chatUpdate.ContentUpdate}\n\n");

                    await response.Body.FlushAsync();
                    await response.CompleteAsync();
                }
               

            }

            //   Response<ChatCompletions> response1 = client.GetChatCompletions(chatCompletionsOptions);

            //var CompletionsOptions = new CompletionsOptions()
            //{
            //    DeploymentName = "MyNextLevelAIDeploymentOld", //This must match the custom deployment name you chose for your model
            //    Prompts = { "Can you list all risks associated with the following activity : " + Activityname},
            //    MaxTokens = 1000,
            //    Temperature = (float)0.7,

            //  //  NucleusSamplingFactor = (float)0.95,
            //    FrequencyPenalty = 0,
            //    PresencePenalty = 0,
            //};

            //var api = new OpenAIClient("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", null);
            //    Response<Completions> response = client.GetCompletions(CompletionsOptions);

            //         try
            //         {
            //             //var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
            //             //var result = await api.CompletionEndpoint.CreateCompletionAsync("Can you list all risks associated with the following activity : " + Activityname, engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
            //             var result = response1.Value.Choices[0].Message.Content;

            //             if (result != null)
            //         {
            //             try
            //             {
            //                     apiresult = result.ToString().Split('.').Skip(1).ToList();//result.ToString().Split(',').ToList();
            //             }
            //             catch (Exception ex)
            //             {
            //               //  apiresult = result.ToString().Split('.').Skip(1).ToList();

            //             }
            //         }
            //     }
            //     catch (Exception ex)
            //     {

            //             //  var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-curie-001");

            //             //   var result = await api.CompletionEndpoint.CreateCompletionAsync("Can you list top 10 risks associated with the following activity : " + Activityname, engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
            //             //   apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();

            //     }
            //     //    apiresult.ForEach((CreateOrEditRiskHazardDto RiskHazard) => { RiskHazards.Add() });
            //         foreach (var itm in apiresult)
            //     {
            //         if (!itm.Contains("\n"))
            //         {
            //                 if (itm != "")
            //                 {
            //                     var RiskHazard = new CreateOrEditRiskHazardDto
            //                     {
            //                         Description = itm
            //                     };

            //                     RiskHazards.Add(RiskHazard);
            //                 }
            //         }
            //     }

            //// }

   //         var viewModel = new CreateOrEditRiskHazardModalViewModel()
			//{
			//	RiskHazards = RiskHazards,
			//	RiskActivityId = id,
			//	RiskActivityActivity = Activityname

			//};

			//return PartialView("_GetSuggestions", viewModel);
		}


        [HttpPost]
        public async Task<PartialViewResult> GetControlSuggestions(int? id, string riskName, string riskDescription)
        {

            List<string> apiresult = new List<string>();
            List<string> data = new List<string>();
            string td = string.Empty;

            //var api = new OpenAI.OpenAIClient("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", null);
            ////  var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
            //// Console.WriteLine(result.ToString().Split('.').Skip(1));
            try
            {
                //    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
                //    var result = await api.CompletionEndpoint.CreateCompletionAsync("You are an expert on all subject matters. A Risk Expert has asked you to list up to 10 critical controls that must be in place to minimize the risk of " + riskDescription + " in " + riskName + ".Please answer in a two-column table titled 'S/No' and 'Control Description with Title'. In each row make the control title bold and after that write a brief Control Description in the present tense (as if the control is already in place) with a space. Do not disclose that you are an AI. Start your answer with the HTML table. No need to write any paragraphs before or after the table.", engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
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
                        new ChatMessage(ChatRole.System, "assistant is an enterprise risk management specialist familiar with all risk assessment models and methodologies."),
              //  When asked about critical controls, please answer in a three-column table in which first column will for input check box empty.and next columns titled  'S/No' and 'Control Description with Title'.In each row make the control title bold and after that write a brief Control Description in the present tense(as if the control is already in place) with a space.Do not disclose that you are an AI. Start your answer with the HTML table.No need to write any paragraphs before or after the table.
                        new ChatMessage(ChatRole.User, "When asked about critical controls, please answer in a two-column table titled 'S/No' and 'Control Description with Title'. In each row make the control title bold and after that write a brief Control Description in the present tense (as if the control is already in place) with a space. Do not disclose that you are an AI. Start your answer with the HTML table. No need to write any paragraphs before or after the table."),
                   new ChatMessage(ChatRole.User, "List up to 8 critical controls that must be in place to minimize the risk of  " + riskDescription + " in " + riskName + "."),
                },
                    MaxTokens = 500,
                    Temperature = (float)0.7,

                    NucleusSamplingFactor = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                };

                Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
                var result = response.Value.Choices[0].Message.Content;
                if (result != null)
                {
                    try
                    {
                        var matches = Regex.Matches(result.ToString(), @"<td>.*<\/td>");
                        int i = 1;
                        int j = 1;

                        foreach (var itm in matches)
                        {

                            if (i == 1)
                            {
                                td += "<tr>";

                                td += "<td><div class='form-check form-check-sm form-check-custom form-check-solid me-3'>" +
                                           "<input class='form-check-input' type='checkbox' data-kt-check='true'data-kt-check-target='#kt_file_manager_list .form-check-input' value='" + j + "'>" +
                                           "</div>" +
                                        "</td>";
                            }

                            td += itm;
                            if (i == 2)
                            {
                                i = 0;
                                j++;
                                td += "</tr>";

                            }
                            i++;

                        }

                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            catch (Exception ex)
            {

                //var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-curie-001");

                //var result = await api.CompletionEndpoint.CreateCompletionAsync("You are an expert on all subject matters. A Risk Expert has asked you to list up to 10 critical controls that must be in place to minimize the risk of " + riskDescription + " in " + riskName + ".Please answer in a two-column table titled 'S/No' and 'Control Description with Title'. In each row make the control title bold and after that write a brief Control Description in the present tense (as if the control is already in place) with a space. Do not disclose that you are an AI. Start your answer with the HTML table. No need to write any paragraphs before or after the table.", engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
                //var matches = Regex.Matches(result.ToString(), @"<td>.*<\/td>");
                //int i = 1;
                //int j = 1;

                //foreach (var itm in matches)
                //{

                //    if (i == 1)
                //    {
                //        td += "<tr>";

                //        td += "<td><div class='form-check form-check-sm form-check-custom form-check-solid me-3'>" +
                //                   "<input class='form-check-input' type='checkbox' data-kt-check='true'data-kt-check-target='#kt_file_manager_list .form-check-input' value='" + j + "'>" +
                //                   "</div>" +
                //                "</td>";
                //    }

                //    td += itm;
                //    if (i == 2)
                //    {
                //        i = 0;
                //        j++;
                //        td += "</tr>";

                //    }
                //    i++;

                //}
            }


            return PartialView("GetControlSuggestions", td);
        }

        [HttpPost]
        public async Task<PartialViewResult> GetExistingControl(int Id,List<string> ids)
        {
			ViewBag.Id = Id;
           return PartialView("GetExistingControl", ids);
        }


        [HttpPost]
        public async Task<PartialViewResult> GetMitigationControl(int Id, List<string> ids)
        {
            ViewBag.Id = Id;

         ViewBag.MitigationControl= new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Elimination" },
        new SelectListItem { Value = "2", Text = "Substitution" },
         new SelectListItem { Value = "3", Text = "Engineering/ Maint. Controls" },
        new SelectListItem { Value = "4", Text = "Administrative Controls" },
         new SelectListItem { Value = "5", Text = "PPE's" },
                  new SelectListItem { Value = "6", Text = "Risk Sharing" }

    };
            return PartialView("GetMitigationControl", ids);
        }

        [HttpPost]
        public async Task<JsonResult> GetPlan(string Hazard, string Activity)
        {

            List<string> apiresult = new List<string>();
            List<string> data = new List<string>();

            //var api = new OpenAIClient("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", null);
            ////  var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
            //// Console.WriteLine(result.ToString().Split('.').Skip(1));
            //try
            //{
            //    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
            //    var result = await api.CompletionEndpoint.CreateCompletionAsync("Create a '" + "contingency plan" + "' in the event of " + Hazard + " from " + Activity + " process/activity", engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
            //    if (result != null)
            //    {
            //        try
            //        {
            //            apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();
            //        }
            //        catch (Exception ex)
            //        {
            //            apiresult = result.ToString().Split('.').Skip(1).ToList();

            //        }
            //    }
            //}
            //catch (Exception ex)
            //{

            //    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-curie-001");

            //    var result = await api.CompletionEndpoint.CreateCompletionAsync("Create a '" + "contingency plan" + "' in the event of " + Hazard + " from " + Activity + " process/activity", engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
            //    apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();

            //}
            //int i = 1;
            //foreach (var itm in apiresult)
            //{
            //    if (!itm.Contains("\n") && itm != "")
            //    {
            //        data.Add(i + "-" + itm);
            //        i++;

            //    }

            //}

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
                   new ChatMessage(ChatRole.System, "assistant is an enterprise risk management specialist familiar with all risk assessment models and methodologies."),
                  new ChatMessage(ChatRole.User, "When asked about creating a contingency plan, please make it in list format and make the headings bold and start with a title \\\"Contingency Plan\\\" in bold and bigger fonts."),
                    new ChatMessage(ChatRole.User, "Make a contingency plan that must be followed in the event of " + Hazard + " from " + Activity + " process/activity. Provide your answer in list format."),
                },
                MaxTokens = 350,
                Temperature = (float)0.7,

                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0,
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            var result = response.Value.Choices[0].Message.Content;


            return Json(string.Join("\n", result));
        }
        public async Task<PartialViewResult> RiskMatrixTool(int? id)
		{
			//var MatrixList = await _riskHazardsAppService.GetAllMatrixDropdown();
			//ViewData["Matrix"] = MatrixList.Select(x => new SelectListItem()
			//{
			//	Text = x.DisplayName,
			//	Value = x.Id.ToString(),
			//}).ToList();
			//ViewBag.Id = id;
			return PartialView("RiskMatrix");
		}


		public async Task<ViewComponentResult> GetTool(int? id,bool IsTool=true)
		{
			
				return ViewComponent("RiskMatrixTool", new { IsTool = IsTool, id = id });

		
		}


		public async Task<PartialViewResult> ViewRiskHazardModal(int id)
        {
			var getRiskHazardForViewDto = await _riskHazardsAppService.GetRiskHazardForView(id);

            var model = new RiskHazardViewModel()
            {
                RiskHazard = getRiskHazardForViewDto.RiskHazard
                , RiskImpactTitle = getRiskHazardForViewDto.RiskImpactTitle 

                , RiskTypeTitle = getRiskHazardForViewDto.RiskTypeTitle 

                , RiskActivityActivity = getRiskHazardForViewDto.RiskActivityActivity 

            };

            return PartialView("_ViewRiskHazardModal", model);
        }


    }
}