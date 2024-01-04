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
using OpenAI;
using System.Text.RegularExpressions;

namespace GRC.Web.Areas.App.Views.Objectives.Components.ObjectiveListing
{
    public class ObjectiveListingViewComponent : GRCViewComponent
    {
        private readonly IObjectivesAppService _objectivesAppService;

        public ObjectiveListingViewComponent(IObjectivesAppService objectivesAppService)
		{
            _objectivesAppService = objectivesAppService;
		
		}


		public async Task<IViewComponentResult> InvokeAsync(string data)
        {
			var KeyResults = new List<CreateOrEditKeyResultDto> { new CreateOrEditKeyResultDto() };
			
			if (data != null)
			{
				List<string> apiresult = new List<string>();

				var api = new OpenAIClient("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", null);
				//  var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
				// Console.WriteLine(result.ToString().Split('.').Skip(1));
				try
				{
					var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");
					var result = await api.CompletionEndpoint.CreateCompletionAsync("Suggest 4 key results for the following objective: " + StripHTML(data), engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
					if (result != null)
					{
						try
						{
							apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();
						}
						catch (Exception ex)
						{
							apiresult = result.ToString().Split('.').Skip(1).ToList();

						}
					}
				}
				catch (Exception ex)
				{

					var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-curie-001");

					var result = await api.CompletionEndpoint.CreateCompletionAsync("Suggest 4 key results for the following objective: " + StripHTML(data), engine: model, temperature: 0.7, max_tokens: 1875, frequencyPenalty: 0, presencePenalty: 0);
					apiresult = result.ToString().Split('.').Skip(1).Where(c => char.IsDigit(c, c.Length - 1)).Select(s => s.Substring(0, s.IndexOf("\n"))).ToList();

				}
				foreach (var itm in apiresult)
				{
					if (!itm.Contains("\n"))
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
