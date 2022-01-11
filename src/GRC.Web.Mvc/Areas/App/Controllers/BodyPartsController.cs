using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.BodyParts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_BodyParts)]
    public class BodyPartsController : GRCControllerBase
    {
        private readonly IBodyPartsAppService _bodyPartsAppService;

        public BodyPartsController(IBodyPartsAppService bodyPartsAppService)
        {
            _bodyPartsAppService = bodyPartsAppService;
        }

        public ActionResult Index()
        {
            var model = new BodyPartsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_BodyParts_Create, AppPermissions.Pages_BodyParts_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetBodyPartForEditOutput getBodyPartForEditOutput;

				if (id.HasValue){
					getBodyPartForEditOutput = await _bodyPartsAppService.GetBodyPartForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getBodyPartForEditOutput = new GetBodyPartForEditOutput{
						BodyPart = new CreateOrEditBodyPartDto()
					};
				}

				var viewModel = new CreateOrEditBodyPartModalViewModel()
				{
					BodyPart = getBodyPartForEditOutput.BodyPart,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewBodyPartModal(int id)
        {
			var getBodyPartForViewDto = await _bodyPartsAppService.GetBodyPartForView(id);

            var model = new BodyPartViewModel()
            {
                BodyPart = getBodyPartForViewDto.BodyPart
            };

            return PartialView("_ViewBodyPartModal", model);
        }


    }
}