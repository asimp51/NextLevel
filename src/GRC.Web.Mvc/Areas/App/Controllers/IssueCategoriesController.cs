using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IssueCategories;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IssueCategories)]
    public class IssueCategoriesController : GRCControllerBase
    {
        private readonly IIssueCategoriesAppService _issueCategoriesAppService;

        public IssueCategoriesController(IIssueCategoriesAppService issueCategoriesAppService)
        {
            _issueCategoriesAppService = issueCategoriesAppService;
        }

        public ActionResult Index()
        {
            var model = new IssueCategoriesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_IssueCategories_Create, AppPermissions.Pages_IssueCategories_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetIssueCategoryForEditOutput getIssueCategoryForEditOutput;

            if (id.HasValue)
            {
                getIssueCategoryForEditOutput = await _issueCategoriesAppService.GetIssueCategoryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getIssueCategoryForEditOutput = new GetIssueCategoryForEditOutput
                {
                    IssueCategory = new CreateOrEditIssueCategoryDto()
                };
            }

            var viewModel = new CreateOrEditIssueCategoryViewModel()
            {
                IssueCategory = getIssueCategoryForEditOutput.IssueCategory,
            };

            return View(viewModel);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetIssueCategoryForEditOutput getIssueCategoryForEditOutput;

            if (id.HasValue)
            {
                getIssueCategoryForEditOutput = await _issueCategoriesAppService.GetIssueCategoryForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getIssueCategoryForEditOutput = new GetIssueCategoryForEditOutput
                {
                    IssueCategory = new CreateOrEditIssueCategoryDto()
                };
            }

            var viewModel = new CreateOrEditIssueCategoryViewModel()
            {
                IssueCategory = getIssueCategoryForEditOutput.IssueCategory,
            };


            return PartialView("_CreateOrEditModal", viewModel);
        }
        public async Task<ActionResult> ViewIssueCategory(int id)
        {
            var getIssueCategoryForViewDto = await _issueCategoriesAppService.GetIssueCategoryForView(id);

            var model = new IssueCategoryViewModel()
            {
                IssueCategory = getIssueCategoryForViewDto.IssueCategory
            };

            return View(model);
        }


    }
}