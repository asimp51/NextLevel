using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SuggestedChanges;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SuggestedChanges)]
    public class SuggestedChangesController : GRCControllerBase
    {
        private readonly ISuggestedChangesAppService _suggestedChangesAppService;

        public SuggestedChangesController(ISuggestedChangesAppService suggestedChangesAppService)
        {
            _suggestedChangesAppService = suggestedChangesAppService;
        }

        public ActionResult Index()
        {
            var model = new SuggestedChangesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_SuggestedChanges_Create, AppPermissions.Pages_SuggestedChanges_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetSuggestedChangeForEditOutput getSuggestedChangeForEditOutput;

				if (id.HasValue){
					getSuggestedChangeForEditOutput = await _suggestedChangesAppService.GetSuggestedChangeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getSuggestedChangeForEditOutput = new GetSuggestedChangeForEditOutput{
						SuggestedChange = new CreateOrEditSuggestedChangeDto()
					};
				}

				var viewModel = new CreateOrEditSuggestedChangeModalViewModel()
				{
					SuggestedChange = getSuggestedChangeForEditOutput.SuggestedChange,
					IncidentIncidentName = getSuggestedChangeForEditOutput.IncidentIncidentName,
					SuggestedChangeIncidentList = await _suggestedChangesAppService.GetAllIncidentForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewSuggestedChangeModal(int id)
        {
			var getSuggestedChangeForViewDto = await _suggestedChangesAppService.GetSuggestedChangeForView(id);

            var model = new SuggestedChangeViewModel()
            {
                SuggestedChange = getSuggestedChangeForViewDto.SuggestedChange
                , IncidentIncidentName = getSuggestedChangeForViewDto.IncidentIncidentName 

            };

            return PartialView("_ViewSuggestedChangeModal", model);
        }


    }
}