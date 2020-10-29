using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.AgendaTasks;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_AgendaTasks)]
    public class AgendaTasksController : GRCControllerBase
    {
        private readonly IAgendaTasksAppService _agendaTasksAppService;

        public AgendaTasksController(IAgendaTasksAppService agendaTasksAppService)
        {
            _agendaTasksAppService = agendaTasksAppService;
        }

        public ActionResult Index()
        {
            var model = new AgendaTasksViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_AgendaTasks_Create, AppPermissions.Pages_AgendaTasks_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetAgendaTaskForEditOutput getAgendaTaskForEditOutput;

				if (id.HasValue){
					getAgendaTaskForEditOutput = await _agendaTasksAppService.GetAgendaTaskForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getAgendaTaskForEditOutput = new GetAgendaTaskForEditOutput{
						AgendaTask = new CreateOrEditAgendaTaskDto()
					};
				getAgendaTaskForEditOutput.AgendaTask.TargetDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditAgendaTaskViewModel()
				{
					AgendaTask = getAgendaTaskForEditOutput.AgendaTask,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewAgendaTask(int id)
        {
			var getAgendaTaskForViewDto = await _agendaTasksAppService.GetAgendaTaskForView(id);

            var model = new AgendaTaskViewModel()
            {
                AgendaTask = getAgendaTaskForViewDto.AgendaTask
            };

            return View(model);
        }


    }
}