using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ChecklistSubClauses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistSubClauses)]
    public class ChecklistSubClausesController : GRCControllerBase
    {
        private readonly IChecklistSubClausesAppService _checklistSubClausesAppService;

        public ChecklistSubClausesController(IChecklistSubClausesAppService checklistSubClausesAppService)
        {
            _checklistSubClausesAppService = checklistSubClausesAppService;
        }

        public ActionResult Index()
        {
            var model = new ChecklistSubClausesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ChecklistSubClauses_Create, AppPermissions.Pages_ChecklistSubClauses_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetChecklistSubClauseForEditOutput getChecklistSubClauseForEditOutput;

				if (id.HasValue){
					getChecklistSubClauseForEditOutput = await _checklistSubClausesAppService.GetChecklistSubClauseForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getChecklistSubClauseForEditOutput = new GetChecklistSubClauseForEditOutput{
						ChecklistSubClause = new CreateOrEditChecklistSubClauseDto()
					};
				}

				var viewModel = new CreateOrEditChecklistSubClauseViewModel()
				{
					ChecklistSubClause = getChecklistSubClauseForEditOutput.ChecklistSubClause,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewChecklistSubClause(int id)
        {
			var getChecklistSubClauseForViewDto = await _checklistSubClausesAppService.GetChecklistSubClauseForView(id);

            var model = new ChecklistSubClauseViewModel()
            {
                ChecklistSubClause = getChecklistSubClauseForViewDto.ChecklistSubClause
            };

            return View(model);
        }


    }
}