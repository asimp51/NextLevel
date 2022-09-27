using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ContextIssues;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ContextIssues)]
    public class ContextIssuesController : GRCControllerBase
    {
        private readonly IContextIssuesAppService _contextIssuesAppService;
        private readonly IRepository<ContextImpact> _contextImpactRepository;

        public ContextIssuesController(IRepository<ContextImpact> contextImpactRepository, IContextIssuesAppService contextIssuesAppService)
        {
            _contextIssuesAppService = contextIssuesAppService;
            _contextImpactRepository = contextImpactRepository;
        }

        public ActionResult Index()
        {
            var model = new ContextIssuesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ContextIssues_Create, AppPermissions.Pages_ContextIssues_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetContextIssueForEditOutput getContextIssueForEditOutput;
            List<ContextImpactDto> contextImpact = null;
            if (id.HasValue)
            {
                getContextIssueForEditOutput = await _contextIssuesAppService.GetContextIssueForEdit(new EntityDto { Id = (int)id });
                contextImpact = await _contextIssuesAppService.GetAllContextImpact((int)id);

            }
            else
            {
                getContextIssueForEditOutput = new GetContextIssueForEditOutput
                {
                    ContextIssue = new CreateOrEditContextIssueDto()
                };
            }

            var viewModel = new CreateOrEditContextIssueViewModel()
            {
                ContextIssue = getContextIssueForEditOutput.ContextIssue,
                IssueTypeIssueTypeName = getContextIssueForEditOutput.IssueTypeIssueTypeName,
                IssueCategoryIssueCategoryName = getContextIssueForEditOutput.IssueCategoryIssueCategoryName,
             //   ContextIssueIssueTypeList = await _contextIssuesAppService.GetAllIssueTypeForTableDropdown(),
              //  ContextIssueIssueCategoryList = await _contextIssuesAppService.GetAllIssueCategoryForTableDropdown(),
                ContextImpactList = contextImpact,
                ContextOrganizationUnitList = await _contextIssuesAppService.GetAllOrganizationUnitForTableDropdown(),

            };

            return View(viewModel);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetContextIssueForEditOutput getContextIssueForEditOutput;
            List<ContextImpactDto> contextImpact = null;
            if (id.HasValue)
            {
                getContextIssueForEditOutput = await _contextIssuesAppService.GetContextIssueForEdit(new EntityDto { Id = (int)id });
                contextImpact = await _contextIssuesAppService.GetAllContextImpact((int)id);


            }
            else
            {
                getContextIssueForEditOutput = new GetContextIssueForEditOutput
                {
                    ContextIssue = new CreateOrEditContextIssueDto()
                };
            }

            var viewModel = new CreateOrEditContextIssueViewModel()
            {
                ContextIssue = getContextIssueForEditOutput.ContextIssue,
                IssueTypeIssueTypeName = getContextIssueForEditOutput.IssueTypeIssueTypeName,
                IssueCategoryIssueCategoryName = getContextIssueForEditOutput.IssueCategoryIssueCategoryName,
             //   ContextIssueIssueTypeList = await _contextIssuesAppService.GetAllIssueTypeForTableDropdown(),
                ContextIssueIssueCategoryList = await _contextIssuesAppService.GetAllIssueCategoryForTableDropdown(),
                ContextImpactList = contextImpact,
                ContextOrganizationUnitList = await _contextIssuesAppService.GetAllOrganizationUnitForTableDropdown(),

            };



            return PartialView("_CreateOrEditModal", viewModel);
        }
        public async Task<ActionResult> ViewContextIssue(int id)
        {
            var getContextIssueForViewDto = await _contextIssuesAppService.GetContextIssueForView(id);

            var model = new ContextIssueViewModel()
            {
                ContextIssue = getContextIssueForViewDto.ContextIssue
                ,
                IssueTypeIssueTypeName = getContextIssueForViewDto.IssueTypeIssueTypeName

                ,
                IssueCategoryIssueCategoryName = getContextIssueForViewDto.IssueCategoryIssueCategoryName

            };

            return View(model);
        }


    }
}