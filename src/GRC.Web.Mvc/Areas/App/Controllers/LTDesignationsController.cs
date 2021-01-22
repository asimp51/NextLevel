using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LTDesignations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_LTDesignations)]
    public class LTDesignationsController : GRCControllerBase
    {
        private readonly ILTDesignationsAppService _ltDesignationsAppService;

        public LTDesignationsController(ILTDesignationsAppService ltDesignationsAppService)
        {
            _ltDesignationsAppService = ltDesignationsAppService;
        }

        public ActionResult Index()
        {
            var model = new LTDesignationsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_Administration_LTDesignations_Create, AppPermissions.Pages_Administration_LTDesignations_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetLTDesignationForEditOutput getLTDesignationForEditOutput;

				if (id.HasValue){
					getLTDesignationForEditOutput = await _ltDesignationsAppService.GetLTDesignationForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLTDesignationForEditOutput = new GetLTDesignationForEditOutput{
						LTDesignation = new CreateOrEditLTDesignationDto()
					};
				}

				var viewModel = new CreateOrEditLTDesignationModalViewModel()
				{
					LTDesignation = getLTDesignationForEditOutput.LTDesignation,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewLTDesignationModal(int id)
        {
			var getLTDesignationForViewDto = await _ltDesignationsAppService.GetLTDesignationForView(id);

            var model = new LTDesignationViewModel()
            {
                LTDesignation = getLTDesignationForViewDto.LTDesignation
            };

            return PartialView("_ViewLTDesignationModal", model);
        }


    }
}