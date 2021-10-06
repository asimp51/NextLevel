using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.IssueTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_IssueTypes)]
    public class IssueTypesController : GRCControllerBase
    {
        private readonly IIssueTypesAppService _issueTypesAppService;

        public IssueTypesController(IIssueTypesAppService issueTypesAppService)
        {
            _issueTypesAppService = issueTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new IssueTypesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_IssueTypes_Create, AppPermissions.Pages_IssueTypes_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetIssueTypeForEditOutput getIssueTypeForEditOutput;

            if (id.HasValue)
            {
                getIssueTypeForEditOutput = await _issueTypesAppService.GetIssueTypeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getIssueTypeForEditOutput = new GetIssueTypeForEditOutput
                {
                    IssueType = new CreateOrEditIssueTypeDto()
                };
            }

            var viewModel = new CreateOrEditIssueTypeViewModel()
            {
                IssueType = getIssueTypeForEditOutput.IssueType,
            };

            return View(viewModel);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetIssueTypeForEditOutput getIssueTypeForEditOutput;

            if (id.HasValue)
            {
                getIssueTypeForEditOutput = await _issueTypesAppService.GetIssueTypeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getIssueTypeForEditOutput = new GetIssueTypeForEditOutput
                {
                    IssueType = new CreateOrEditIssueTypeDto()
                };
            }

            var viewModel = new CreateOrEditIssueTypeViewModel()
            {
                IssueType = getIssueTypeForEditOutput.IssueType,
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }
        public async Task<ActionResult> ViewIssueType(int id)
        {
            var getIssueTypeForViewDto = await _issueTypesAppService.GetIssueTypeForView(id);

            var model = new IssueTypeViewModel()
            {
                IssueType = getIssueTypeForViewDto.IssueType
            };

            return View(model);
        }


    }
}