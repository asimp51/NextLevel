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

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementReviewAgendas)]
    public class ManagementReviewAgendasController : GRCControllerBase
    {
        private readonly IManagementReviewAgendasAppService _managementReviewAgendasAppService;

        public ManagementReviewAgendasController(IManagementReviewAgendasAppService managementReviewAgendasAppService)
        {
            _managementReviewAgendasAppService = managementReviewAgendasAppService;
        }

        public ActionResult Index()
        {
            var model = new ManagementReviewAgendasViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ManagementReviewAgendas_Create, AppPermissions.Pages_ManagementReviewAgendas_Edit)]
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