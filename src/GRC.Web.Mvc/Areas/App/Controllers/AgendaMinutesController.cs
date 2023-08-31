using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Web.Areas.App.Models.AgendaMinutes;
using GRC.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using OpenAI;
using OpenXmlPowerTools;
using Syncfusion.XlsIO.Implementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class AgendaMinutesController : GRCControllerBase
    {
        private readonly IAgendaMinutesAppService _agendaMinutesAppService;
        private readonly IRepository<AgendaMinute> _agendaMinuteRepository;
        private readonly IRepository<AgendaTask> _agendaTaskRepository;
        private readonly IRepository<User, long> _userRepository;

        public AgendaMinutesController(IRepository<User, long> userRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<AgendaMinute> agendaMinuteRepository, IAgendaMinutesAppService agendaMinutesAppService)
        {
            _agendaMinutesAppService = agendaMinutesAppService;
            _agendaMinuteRepository = agendaMinuteRepository;
            _agendaTaskRepository = agendaTaskRepository;
            _userRepository = userRepository;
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
            var api = new OpenAIClient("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", null);

            if (IsGrammer)
            
                 
                {
                //Try to get the engine details from the API
                try
                {
                    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");

                    //Create a completion using the API
                    var result = await api.CompletionEndpoint.CreateCompletionAsync("Fix all spelling and grammatical errors and rewrite the following in more professional manner: " + StripHTML(Notes), engine: model, temperature: 0.7, max_tokens: 2875, frequencyPenalty: 0, presencePenalty: 0);
                    //Return the result as a JSON string
                    return Json(result.Completions[0].Text);

                }
                //Catch any exceptions
                catch (Exception ex)
                {

                    //Get the engine details from the API
                    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-curie-001");

                    //Create a completion using the API
                    var result = await api.CompletionEndpoint.CreateCompletionAsync("Fix all spelling and grammatical errors and rewrite the following in more professional manner: " + StripHTML(Notes), engine: model, temperature: 0.7, max_tokens: 2875, frequencyPenalty: 0, presencePenalty: 0);
                    //Return the result as a JSON string
                    return Json(result.Completions[0].Text);

                }

            }
            else
            {
                //Try to get the engine details from the API
                try
                {
                    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-davinci-003");

                    //Create a completion using the API
                    var result = await api.CompletionEndpoint.CreateCompletionAsync("Fix the Grammatical errors in the following:: " + StripHTML(Notes), engine: model, temperature: 0.7, max_tokens: 2875, frequencyPenalty: 0, presencePenalty: 0);
                    //Return the result as a JSON string
                    return Json(result.Completions[0].Text);

                }
                //Catch any exceptions
                catch (Exception ex)
                {

                    //Get the engine details from the API
                    var model = await api.EnginesEndpoint.GetEngineDetailsAsync("text-curie-001");

                    //Create a completion using the API
                    var result = await api.CompletionEndpoint.CreateCompletionAsync("Fix the Grammatical errors in the following:: " + StripHTML(Notes), engine: model, temperature: 0.7, max_tokens: 2875, frequencyPenalty: 0, presencePenalty: 0);
                    //Return the result as a JSON string
                    return Json(result.Completions[0].Text);

                }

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