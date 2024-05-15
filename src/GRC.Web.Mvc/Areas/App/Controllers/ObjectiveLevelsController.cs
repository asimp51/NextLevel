using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ObjectiveLevels;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ObjectiveLevels)]
    public class ObjectiveLevelsController : GRCControllerBase
    {
        private readonly IObjectiveLevelsAppService _objectiveLevelsAppService;

        public ObjectiveLevelsController(IObjectiveLevelsAppService objectiveLevelsAppService)
        {
            _objectiveLevelsAppService = objectiveLevelsAppService;
        }

        public ActionResult Index()
        {
            var model = new ObjectiveLevelsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_ObjectiveLevels_Create, AppPermissions.Pages_ObjectiveLevels_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id,int? Type)
			{
				GetObjectiveLevelForEditOutput getObjectiveLevelForEditOutput;

				if (id.HasValue){
					getObjectiveLevelForEditOutput = await _objectiveLevelsAppService.GetObjectiveLevelForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getObjectiveLevelForEditOutput = new GetObjectiveLevelForEditOutput{
						ObjectiveLevel = new CreateOrEditObjectiveLevelDto {Type =Type}
					};
				}

				var viewModel = new CreateOrEditObjectiveLevelModalViewModel()
				{
					ObjectiveLevel = getObjectiveLevelForEditOutput.ObjectiveLevel,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewObjectiveLevelModal(int id)
        {
			var getObjectiveLevelForViewDto = await _objectiveLevelsAppService.GetObjectiveLevelForView(id);

            var model = new ObjectiveLevelViewModel()
            {
                ObjectiveLevel = getObjectiveLevelForViewDto.ObjectiveLevel
            };

            return PartialView("_ViewObjectiveLevelModal", model);
        }


    }
}