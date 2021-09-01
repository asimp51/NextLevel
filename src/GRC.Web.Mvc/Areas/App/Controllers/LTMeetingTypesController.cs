using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LTMeetingTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_LTMeetingTypes)]
    public class LTMeetingTypesController : GRCControllerBase
    {
        private readonly ILTMeetingTypesAppService _ltMeetingTypesAppService;

        public LTMeetingTypesController(ILTMeetingTypesAppService ltMeetingTypesAppService)
        {
            _ltMeetingTypesAppService = ltMeetingTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new LTMeetingTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_Administration_LTMeetingTypes_Create, AppPermissions.Pages_Administration_LTMeetingTypes_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetLTMeetingTypeForEditOutput getLTMeetingTypeForEditOutput;

				if (id.HasValue){
					getLTMeetingTypeForEditOutput = await _ltMeetingTypesAppService.GetLTMeetingTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLTMeetingTypeForEditOutput = new GetLTMeetingTypeForEditOutput{
						LTMeetingType = new CreateOrEditLTMeetingTypeDto()
					};
				}

				var viewModel = new CreateOrEditLTMeetingTypeModalViewModel()
				{
					LTMeetingType = getLTMeetingTypeForEditOutput.LTMeetingType,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewLTMeetingTypeModal(int id)
        {
			var getLTMeetingTypeForViewDto = await _ltMeetingTypesAppService.GetLTMeetingTypeForView(id);

            var model = new LTMeetingTypeViewModel()
            {
                LTMeetingType = getLTMeetingTypeForViewDto.LTMeetingType
            };

            return PartialView("_ViewLTMeetingTypeModal", model);
        }


    }
}