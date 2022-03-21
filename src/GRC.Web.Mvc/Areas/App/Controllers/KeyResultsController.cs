using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.KeyResults;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_KeyResults)]
    public class KeyResultsController : GRCControllerBase
    {
        private readonly IKeyResultsAppService _keyResultsAppService;

        public KeyResultsController(IKeyResultsAppService keyResultsAppService)
        {
            _keyResultsAppService = keyResultsAppService;
        }

        public ActionResult Index()
        {
            var model = new KeyResultsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_KeyResults_Create, AppPermissions.Pages_KeyResults_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetKeyResultForEditOutput getKeyResultForEditOutput;

				if (id.HasValue){
					getKeyResultForEditOutput = await _keyResultsAppService.GetKeyResultForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getKeyResultForEditOutput = new GetKeyResultForEditOutput{
						KeyResult = new CreateOrEditKeyResultDto()
					};
				}

				var viewModel = new CreateOrEditKeyResultViewModel()
				{
					KeyResult = getKeyResultForEditOutput.KeyResult,
					UserName = getKeyResultForEditOutput.UserName,
					ObjectiveDescription = getKeyResultForEditOutput.ObjectiveDescription,
					KeyResultUserList = await _keyResultsAppService.GetAllUserForTableDropdown(),
					KeyResultObjectiveList = await _keyResultsAppService.GetAllObjectiveForTableDropdown(),                
				};

				return View(viewModel);
			}

		public async Task<PartialViewResult> CreateOrEditModal(int? id, int? MasterRecordId)
		{
			GetKeyResultForEditOutput getKeyResultForEditOutput;

			if (id.HasValue)
			{
				getKeyResultForEditOutput = await _keyResultsAppService.GetKeyResultForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getKeyResultForEditOutput = new GetKeyResultForEditOutput
				{
					KeyResult = new CreateOrEditKeyResultDto()
				};
			}

			var viewModel = new CreateOrEditKeyResultViewModel()
			{
				KeyResult = getKeyResultForEditOutput.KeyResult,
				UserName = getKeyResultForEditOutput.UserName,
				MasterRecordId = MasterRecordId,
				ObjectiveDescription = getKeyResultForEditOutput.ObjectiveDescription,
				KeyResultUserList = await _keyResultsAppService.GetAllUserForTableDropdown(),
				KeyResultObjectiveList = await _keyResultsAppService.GetAllObjectiveForTableDropdown(),
			};
	

			return PartialView("_CreateOrEditModal", viewModel);
		}


		public async Task<ActionResult> ViewKeyResult(int id)
        {
			var getKeyResultForViewDto = await _keyResultsAppService.GetKeyResultForView(id);

            var model = new KeyResultViewModel()
            {
                KeyResult = getKeyResultForViewDto.KeyResult
                , UserName = getKeyResultForViewDto.UserName 

                , ObjectiveDescription = getKeyResultForViewDto.ObjectiveDescription 

            };

            return View(model);
        }


    }
}