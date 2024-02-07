using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SkillSetResults;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class SkillSetResultsController : GRCControllerBase
    {
        private readonly ISkillSetResultsAppService _skillSetResultsAppService;

        public SkillSetResultsController(ISkillSetResultsAppService skillSetResultsAppService)
        {
            _skillSetResultsAppService = skillSetResultsAppService;

        }

        public ActionResult Index()
        {
            var model = new SkillSetResultsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? skillSetId, int? UserId, int? ParentId)
        {
            GetSkillSetResultForEditOutput getSkillSetResultForEditOutput;

            if (id!=0)
            {
                getSkillSetResultForEditOutput = await _skillSetResultsAppService.GetSkillSetResultForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSkillSetResultForEditOutput = new GetSkillSetResultForEditOutput
                {
                    SkillSetResult = new CreateOrEditSkillSetResultDto
					{
						SkillSetId = skillSetId.Value,
						UserId = UserId,
                        pa
					}
				};
            }

            var viewModel = new CreateOrEditSkillSetResultModalViewModel()
            {
                SkillSetResult = getSkillSetResultForEditOutput.SkillSetResult,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewSkillSetResultModal(int id)
        {
            var getSkillSetResultForViewDto = await _skillSetResultsAppService.GetSkillSetResultForView(id);

            var model = new SkillSetResultViewModel()
            {
                SkillSetResult = getSkillSetResultForViewDto.SkillSetResult
            };

            return PartialView("_ViewSkillSetResultModal", model);
        }

    }
}