using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ChecklistMasters;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistMasters)]
    public class ChecklistMastersController : GRCControllerBase
    {
        private readonly IChecklistMastersAppService _checklistMastersAppService;

        public ChecklistMastersController(IChecklistMastersAppService checklistMastersAppService)
        {
            _checklistMastersAppService = checklistMastersAppService;
        }

        public ActionResult Index()
        {
            var model = new ChecklistMastersViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ChecklistMasters_Create, AppPermissions.Pages_ChecklistMasters_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetChecklistMasterForEditOutput getChecklistMasterForEditOutput;

				if (id.HasValue){
					getChecklistMasterForEditOutput = await _checklistMastersAppService.GetChecklistMasterForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getChecklistMasterForEditOutput = new GetChecklistMasterForEditOutput{
						ChecklistMaster = new CreateOrEditChecklistMasterDto()
					};
				}

				var viewModel = new CreateOrEditChecklistMasterViewModel()
				{
					ChecklistMaster = getChecklistMasterForEditOutput.ChecklistMaster,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewChecklistMaster(int id)
        {
			var getChecklistMasterForViewDto = await _checklistMastersAppService.GetChecklistMasterForView(id);

            var model = new ChecklistMasterViewModel()
            {
                ChecklistMaster = getChecklistMasterForViewDto.ChecklistMaster
            };

            return View(model);
        }


    }
}