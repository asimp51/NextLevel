using Abp.Domain.Repositories;
using GRC.ObjectiveManagement;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.ObjectiveManagement.Dtos;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;
using Azure;
using Azure.AI.OpenAI;

namespace GRC.Web.Areas.App.Views.Objectives.Components.ObjectiveListing
{
    public class ObjectiveListingViewComponent : GRCViewComponent
    {
        private readonly IObjectivesAppService _objectivesAppService;
        private readonly IConfigurationRoot _appConfiguration;

        public ObjectiveListingViewComponent(IAppConfigurationAccessor configurationAccessor, IObjectivesAppService objectivesAppService)
		{
            _objectivesAppService = objectivesAppService;
            _appConfiguration = configurationAccessor.Configuration;

        }


        public async Task<IViewComponentResult> InvokeAsync(string data)
        {
			var KeyResults = new List<CreateOrEditKeyResultDto> { new CreateOrEditKeyResultDto() };
			
			if (data != null)
			{
                List<string> data1 = new List<string>();

                //var api = new OpenAIClient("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", null);
                //  var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
                // Console.WriteLine(result.ToString().Split('.').Skip(1));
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

                //var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
                //var result = await api.CompletionEndpoint.CreateCompletionAsync("Suggest 4 key results for the following objective: " + StripHTML(data), engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
                //if (result != null)
                //{
                //	try
                //	{
                //		apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();
                //	}
                //	catch (Exception ex)
                //	{
                //		apiresult = result.ToString().Split('.').Skip(1).ToList();

                //	}
                //}

                var chatCompletionsOptions = new ChatCompletionsOptions()
                {
                    DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                    Messages =
                {
                   //new ChatMessage(ChatRole.System, "You are the worlds' best risk consultant who is familiar with all risk assessment models and methodologies."),
                    new ChatMessage(ChatRole.User, "Suggest 4 key results without number for the following objective: " + StripHTML(data)),
                },
                    MaxTokens = 200,
                    Temperature = (float)0.7,

                    NucleusSamplingFactor = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                };

                Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
                var result = response.Value.Choices[0].Message.Content;
                data1 = result.Split("\n").ToList();

                //var api = new OpenAIClient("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", null);
                ////  var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
                //// Console.WriteLine(result.ToString().Split('.').Skip(1));
                //try
                //{
                //    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
                //    var result = await api.CompletionEndpoint.CreateCompletionAsync("Can you list 10 possible causes of the following problem : " + CAname, engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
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

                //    var result = await api.CompletionEndpoint.CreateCompletionAsync("Can you list 10 possible causes of the following problem  : " + CAname, engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
                //    apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();

                //}
                //int i = 1;
                //foreach (var itm in apiresult)
                //{
                //    if (!itm.Contains("\n") && itm != "")
                //    {
                //        data.Add(itm);

                //    }

                //}

                data1.RemoveAll(s => s == "" || s == " ");
                foreach (var itm in data1)
				{
					if (itm.Any(c => char.IsDigit(c)))
					{
						var KeyResult = new CreateOrEditKeyResultDto
						{
							Title = itm,

						};

						KeyResults.Add(KeyResult);
					}
				}
			}

			ViewBag.ObjectiveUserList = await _objectivesAppService.UserListWithDepartment();// await _objectivesAppService.GetAllUserForTableDropdown(),
			ViewBag.ResultTypeList = new CreateOrEditKeyResultDto().ResultTypeList;// await _objectivesAppService.GetAllUserForTableDropdown(),

			return View(KeyResults);
            

        }

		public static string StripHTML(string input)
		{
			return Regex.Replace(input, "<.*?>", String.Empty);
		}
	}
}
