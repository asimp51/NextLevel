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
using GRC.Authorization.Users;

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

        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? skillSetId, int? UserId, int? ParentId, string title ,string UserName)
        {
            GetSkillSetResultForEditOutput getSkillSetResultForEditOutput;

            if (id!=0)
            {
                getSkillSetResultForEditOutput = await _skillSetResultsAppService.GetSkillSetResultForEdit(new EntityDto { Id = (int)id });
                getSkillSetResultForEditOutput.SkillSetResult.Title = title;
                getSkillSetResultForEditOutput.SkillSetResult.Username = UserName;
            }
            else
            {
                getSkillSetResultForEditOutput = new GetSkillSetResultForEditOutput
                {
                    SkillSetResult = new CreateOrEditSkillSetResultDto
					{
						SkillSetId = skillSetId.Value,
						UserId = UserId,
                        ParentId= ParentId,
                        ManagerId =await _skillSetResultsAppService.GetUserManagerId(UserId.Value),
                        Username=UserName,
                        Title=title,
					}
				};
            }

            var viewModel = new CreateOrEditSkillSetResultModalViewModel()
            {
                SkillSetResult = getSkillSetResultForEditOutput.SkillSetResult,
				UserList = await _skillSetResultsAppService.UserListWithDepartment(),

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