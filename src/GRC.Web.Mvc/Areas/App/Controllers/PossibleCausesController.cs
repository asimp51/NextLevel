using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.PossibleCauses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_PossibleCauses)]
    public class PossibleCausesController : GRCControllerBase
    {
        private readonly IPossibleCausesAppService _possibleCausesAppService;

        public PossibleCausesController(IPossibleCausesAppService possibleCausesAppService)
        {
            _possibleCausesAppService = possibleCausesAppService;
        }

        public ActionResult Index()
        {
            var model = new PossibleCausesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_PossibleCauses_Create, AppPermissions.Pages_PossibleCauses_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetPossibleCauseForEditOutput getPossibleCauseForEditOutput;

				if (id.HasValue){
					getPossibleCauseForEditOutput = await _possibleCausesAppService.GetPossibleCauseForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getPossibleCauseForEditOutput = new GetPossibleCauseForEditOutput{
						PossibleCause = new CreateOrEditPossibleCauseDto()
					};
				}

				var viewModel = new CreateOrEditPossibleCauseModalViewModel()
				{
					PossibleCause = getPossibleCauseForEditOutput.PossibleCause,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewPossibleCauseModal(int id)
        {
			var getPossibleCauseForViewDto = await _possibleCausesAppService.GetPossibleCauseForView(id);

            var model = new PossibleCauseViewModel()
            {
                PossibleCause = getPossibleCauseForViewDto.PossibleCause
            };

            return PartialView("_ViewPossibleCauseModal", model);
        }


    }
}