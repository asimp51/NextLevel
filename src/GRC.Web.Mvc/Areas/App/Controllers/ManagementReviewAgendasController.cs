using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ManagementReviewAgendas;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MRM;
using GRC.MRM.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;
using System.Linq;
using System.Linq.Dynamic.Core;
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class ManagementReviewAgendasController : GRCControllerBase
    {
        private readonly IManagementReviewAgendasAppService _managementReviewAgendasAppService;
        private readonly IRepository<AgendaTask> _agendaTaskRepository;

        public ManagementReviewAgendasController(IRepository<AgendaTask> agendaTaskRepository,IManagementReviewAgendasAppService managementReviewAgendasAppService)
        {
            _managementReviewAgendasAppService = managementReviewAgendasAppService;
            _agendaTaskRepository = agendaTaskRepository;
        }

        public ActionResult Index()
        {
            var model = new ManagementReviewAgendasViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetManagementReviewAgendaForEditOutput getManagementReviewAgendaForEditOutput;

				if (id.HasValue){
					getManagementReviewAgendaForEditOutput = await _managementReviewAgendasAppService.GetManagementReviewAgendaForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getManagementReviewAgendaForEditOutput = new GetManagementReviewAgendaForEditOutput{
						ManagementReviewAgenda = new CreateOrEditManagementReviewAgendaDto()
					};
				}

				var viewModel = new CreateOrEditManagementReviewAgendaViewModel()
				{
					ManagementReviewAgenda = getManagementReviewAgendaForEditOutput.ManagementReviewAgenda,                
				};

				return View(viewModel);
			}

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetManagementReviewAgendaForEditOutput getManagementReviewAgendaForEditOutput;
            List<CreateOrEditAgendaTaskDto> task = new List<CreateOrEditAgendaTaskDto>();

            if (id.HasValue)
            {
                getManagementReviewAgendaForEditOutput = await _managementReviewAgendasAppService.GetManagementReviewAgendaForEdit(new EntityDto { Id = (int)id });
                //task = ObjectMapper.Map<List<CreateOrEditAgendaTaskDto>>(from m in _agendaTaskRepository.GetAll()
                //                                                         where m.MasterRecordId == id && m.ModuleId== (int)GRC.Status.ModuleStatusNames.ChatModuleName.ManagementReview
                //                                                         select m).ToList();
            }
            else
            {
                getManagementReviewAgendaForEditOutput = new GetManagementReviewAgendaForEditOutput
                {
                    ManagementReviewAgenda = new CreateOrEditManagementReviewAgendaDto()
                };
            }

            var viewModel = new CreateOrEditManagementReviewAgendaViewModel()
            {
                ManagementReviewAgenda = getManagementReviewAgendaForEditOutput.ManagementReviewAgenda,
            //    AgendaTask = task,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<ActionResult> ViewManagementReviewAgenda(int id)
        {
			var getManagementReviewAgendaForViewDto = await _managementReviewAgendasAppService.GetManagementReviewAgendaForView(id);

            var model = new ManagementReviewAgendaViewModel()
            {
                ManagementReviewAgenda = getManagementReviewAgendaForViewDto.ManagementReviewAgenda
            };

            return View(model);
        }


    }
}