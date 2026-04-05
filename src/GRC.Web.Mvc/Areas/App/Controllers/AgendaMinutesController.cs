using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using OpenAI;
using System.ClientModel;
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
using Microsoft.Rest.Azure;
using OpenAI.Chat;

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
        private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;

        public AgendaMinutesController(IRepository<ManagementReviewAgenda> managementReviewAgendaRepository,IAppConfigurationAccessor configurationAccessor, IRepository<User, long> userRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<AgendaMinute> agendaMinuteRepository, IAgendaMinutesAppService agendaMinutesAppService)
        {
            _agendaMinutesAppService = agendaMinutesAppService;
            _agendaMinuteRepository = agendaMinuteRepository;
            _agendaTaskRepository = agendaTaskRepository;
            _userRepository = userRepository;
            _appConfiguration = configurationAccessor.Configuration;
            _managementReviewAgendaRepository = managementReviewAgendaRepository;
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
            var agendaminute = (from m in _managementReviewAgendaRepository.GetAll()
                                where m.Id == id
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
        public async Task<JsonResult> GetAIData(string Notes, bool IsGrammer)
        {
            //var api = new OpenAIClient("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", null);
            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            var deployment = _appConfiguration["AzureOpenAI:DeploymentName"] ?? "NextLevelAIDeployment";

            ChatClient chatClient = new ChatClient(
                credential: new ApiKeyCredential(key),
                model: deployment,
                options: new OpenAIClientOptions
                {
                    Endpoint = new Uri(endpoint),
                    NetworkTimeout = TimeSpan.FromMinutes(25)
                });

            if (IsGrammer)
            {

                ChatMessage[] messages =
           {
              // new SystemChatMessage("You are a helpful assistant that helps describe images."),
                new UserChatMessage("Fix all spelling and grammatical errors and rewrite the following in more professional manner: " + StripHTML(Notes))
                };
                //var options = new ChatCompletionOptions()
                //{
                //    MaxTokens = 2048,
                //};

                ChatCompletion completion = chatClient.CompleteChat(messages);
                // System messages represent instructions or other guidance about how the assistant should behave
                //new SystemChatMessage("You are a helpful assistant that talks like a pirate."),
                //// User messages represent user input, whether historical or the most recen tinput
                //new UserChatMessage("Hi, can you help me?"),
                //// Assistant messages in a request represent conversation history for responses
                //new AssistantChatMessage("Arrr! Of course, me hearty! What can I do for ye?"),



                var result = completion.Content[0].Text;
                return Json(result);


            }
            else
            {

           
                ChatCompletion completion = chatClient.CompleteChat(
                              // System messages represent instructions or other guidance about how the assistant should behave
                              //new SystemChatMessage("You are a helpful assistant that talks like a pirate."),
                              //// User messages represent user input, whether historical or the most recen tinput
                              //new UserChatMessage("Hi, can you help me?"),
                              //// Assistant messages in a request represent conversation history for responses
                              //new AssistantChatMessage("Arrr! Of course, me hearty! What can I do for ye?"),
                              new UserChatMessage("Fix the Grammatical errors in the following:: " + StripHTML(Notes)+". Do not write anything before and after this.")
              
                          );


                var result = completion.Content[0].Text;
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