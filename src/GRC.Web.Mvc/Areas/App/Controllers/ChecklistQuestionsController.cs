using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ChecklistQuestions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistQuestions)]
    public class ChecklistQuestionsController : GRCControllerBase
    {
        private readonly IChecklistQuestionsAppService _checklistQuestionsAppService;

        public ChecklistQuestionsController(IChecklistQuestionsAppService checklistQuestionsAppService)
        {
            _checklistQuestionsAppService = checklistQuestionsAppService;
        }

        public ActionResult Index()
        {
            var model = new ChecklistQuestionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ChecklistQuestions_Create, AppPermissions.Pages_ChecklistQuestions_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetChecklistQuestionForEditOutput getChecklistQuestionForEditOutput;

				if (id.HasValue){
					getChecklistQuestionForEditOutput = await _checklistQuestionsAppService.GetChecklistQuestionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getChecklistQuestionForEditOutput = new GetChecklistQuestionForEditOutput{
						ChecklistQuestion = new CreateOrEditChecklistQuestionDto()
					};
				}

				var viewModel = new CreateOrEditChecklistQuestionViewModel()
				{
					ChecklistQuestion = getChecklistQuestionForEditOutput.ChecklistQuestion,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewChecklistQuestion(int id)
        {
			var getChecklistQuestionForViewDto = await _checklistQuestionsAppService.GetChecklistQuestionForView(id);

            var model = new ChecklistQuestionViewModel()
            {
                ChecklistQuestion = getChecklistQuestionForViewDto.ChecklistQuestion
            };

            return View(model);
        }


    }
}