using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Azure.AI.OpenAI;
using Azure;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Web.Areas.App.Models.AgendaMinutes;
using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using OpenXmlPowerTools;
using Syncfusion.XlsIO.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using GRC.Configuration;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class AgendaMinutesController : GRCControllerBase
    {
        private readonly IAgendaMinutesAppService _agendaMinutesAppService;
        private readonly IRepository<AgendaMinute> _agendaMinuteRepository;
        private readonly IRepository<AgendaTask> _agendaTaskRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IConfigurationRoot _appConfiguration;

        public AgendaMinutesController(IAppConfigurationAccessor configurationAccessor,IRepository<User, long> userRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<AgendaMinute> agendaMinuteRepository, IAgendaMinutesAppService agendaMinutesAppService)
        {
            _agendaMinutesAppService = agendaMinutesAppService;
            _agendaMinuteRepository = agendaMinuteRepository;
            _agendaTaskRepository = agendaTaskRepository;
            _userRepository = userRepository;
            _appConfiguration = configurationAccessor.Configuration;

        }

        public ActionResult Index()
        {
            var model = new AgendaMinutesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }


        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetAgendaMinuteForEditOutput getAgendaMinuteForEditOutput;
            List<User> Responsibility = null;

            List<CreateOrEditAgendaTaskDto> task = new List<CreateOrEditAgendaTaskDto>();
            var agendaminute = (from m in _agendaMinuteRepository.GetAll()
                                where m.AgendaId == id
                                select m).FirstOrDefault();


            if (agendaminute != null)
            {
                task = ObjectMapper.Map<List<CreateOrEditAgendaTaskDto>>(from m in _agendaTaskRepository.GetAll()
                                                                         where m.MasterRecordId == agendaminute.Id
                                                                         select m).ToList();
                getAgendaMinuteForEditOutput = new GetAgendaMinuteForEditOutput
                {
                    AgendaMinute = ObjectMapper.Map<CreateOrEditAgendaMinuteDto>(agendaminute)
                };
            }

            else
            {
                getAgendaMinuteForEditOutput = new GetAgendaMinuteForEditOutput
                {
                    AgendaMinute = new CreateOrEditAgendaMinuteDto
                    {
                        AgendaId = id.Value
                    }
                };
            }
         //   Responsibility = _userRepository.GetAllList();

            var viewModel = new CreateOrEditAgendaMinuteModalViewModel()
            {
                AgendaMinute = getAgendaMinuteForEditOutput.AgendaMinute,
                AgendaTask = task,
             //   Responsibility = Responsibility

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }
        public static string StripHTML(string input)
        {
            return Regex.Replace(input, "<.*?>", String.Empty);
        }
        [HttpPost]
        public async Task<JsonResult> GetAIData(string Notes,bool IsGrammer)
        {
            //var api = new OpenAIClient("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", null);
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
            if (IsGrammer)
            
                 
                {
                //Try to get the engine details from the API
            
                    //var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");

                    //Create a completion using the API
                    // var result = await api.CompletionEndpoint.CreateCompletionAsync("Fix all spelling and grammatical errors and rewrite the following in more professional manner: " + StripHTML(Notes), engine: model, temperature: 0.7, max_tokens: 2875, frequencyPenalty: 0, presencePenalty: 0);
                    //Return the result as a JSON string
                    var chatCompletionsOptions = new ChatCompletionsOptions()
                    {
                        DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                        Messages =
                {
                   //new ChatMessage(ChatRole.System, "You are the worlds' best risk consultant who is familiar with all risk assessment models and methodologies."),
                    new ChatMessage(ChatRole.User, "Fix all spelling and grammatical errors and rewrite the following in more professional manner: " + StripHTML(Notes)),
                },
                        MaxTokens = 300,
                        Temperature = (float)0.7,

                        NucleusSamplingFactor = (float)0.95,
                        FrequencyPenalty = 0,
                        PresencePenalty = 0,
                    };

                    Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
                    var result = response.Value.Choices[0].Message.Content;
                    return Json(result);


            }
            else
            {
               
                    //var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");

                    ////Create a completion using the API
                    //var result = await api.CompletionEndpoint.CreateCompletionAsync("Fix the Grammatical errors in the following:: " + StripHTML(Notes), engine: model, temperature: 0.7, max_tokens: 2875, frequencyPenalty: 0, presencePenalty: 0);
                    ////Return the result as a JSON string
                    var chatCompletionsOptions = new ChatCompletionsOptions()
                    {
                        DeploymentName = "MyNextLevelAIDeployment", //This must match the custom deployment name you chose for your model
                        Messages =
                {
                   //new ChatMessage(ChatRole.System, "You are the worlds' best risk consultant who is familiar with all risk assessment models and methodologies."),
                    new ChatMessage(ChatRole.User, "Fix the Grammatical errors in the following:: " + StripHTML(Notes)),
                },
                        MaxTokens = 300,
                        Temperature = (float)0.7,

                        NucleusSamplingFactor = (float)0.95,
                        FrequencyPenalty = 0,
                        PresencePenalty = 0,
                    };

                    Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
                    var result = response.Value.Choices[0].Message.Content;
                    return Json(result);

                
              

            }
        }

        //[HttpPost]
        //public async Task<PartialViewResult> GetKR(int? id)
        //{
        //    var AgendaTask = ObjectMapper.Map<List<CreateOrEditAgendaTaskDto>>(from o in await _agendaTaskRepository.GetAllListAsync()
        //                                                                       where o.MasterRecordId == id && o.ModuleId == 2
        //                                                                       select o).ToList();
        //    //foreach (var itm in AgendaTask)
        //    //{
        //    //	var data = await _todolistsAppService.GetAllTodo(itm.Id.Value);
        //    //	var abc = data;
        //    //}

        //    //var viewModel = new CreateOrEditObjectiveViewModel()
        //    //{
        //    //    Objective = new CreateOrEditObjectiveDto { Id = id },

        //    //    AgendaTask = AgendaTask,
        //    //    Todo = TodoList
        //    //};




        //    return PartialView("_GetKR", viewModel);
        //}
        public async Task<PartialViewResult> ViewAgendaMinuteModal(int id)
        {
            var getAgendaMinuteForViewDto = await _agendaMinutesAppService.GetAgendaMinuteForView(id);

            var model = new AgendaMinuteViewModel()
            {
                AgendaMinute = getAgendaMinuteForViewDto.AgendaMinute
            };

            return PartialView("_ViewAgendaMinuteModal", model);
        }


    }
}