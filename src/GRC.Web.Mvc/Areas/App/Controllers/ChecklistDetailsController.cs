using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ChecklistDetails;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.App.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails)]
    public class ChecklistDetailsController : GRCControllerBase
    {
        private readonly IChecklistDetailsAppService _checklistDetailsAppService;

        public ChecklistDetailsController(IChecklistDetailsAppService checklistDetailsAppService)
        {
            _checklistDetailsAppService = checklistDetailsAppService;
        }

        public ActionResult Index()
        {
            var model = new ChecklistDetailsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails_Create, AppPermissions.Pages_ChecklistDetails_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetChecklistDetailForEditOutput getChecklistDetailForEditOutput;

				if (id.HasValue){
					getChecklistDetailForEditOutput = await _checklistDetailsAppService.GetChecklistDetailForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getChecklistDetailForEditOutput = new GetChecklistDetailForEditOutput{
						ChecklistDetail = new CreateOrEditChecklistDetailDto()
					};
				}

				var viewModel = new CreateOrEditChecklistDetailViewModel()
				{
					ChecklistDetail = getChecklistDetailForEditOutput.ChecklistDetail,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewChecklistDetail(int id)
        {
			var getChecklistDetailForViewDto = await _checklistDetailsAppService.GetChecklistDetailForView(id);

            var model = new ChecklistDetailViewModel()
            {
                ChecklistDetail = getChecklistDetailForViewDto.ChecklistDetail
            };

            return View(model);
        }


    }
}