using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InternalIssues;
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
    [AbpMvcAuthorize(AppPermissions.Pages_InternalIssues)]
    public class InternalIssuesController : GRCControllerBase
    {
        private readonly IInternalIssuesAppService _internalIssuesAppService;
        private readonly IRepository<ContextImpact> _contextImpactRepository;
        private readonly IRepository<ContextIssue> _contextIssueRepository;


        public InternalIssuesController(IRepository<ContextIssue> contextIssueRepository,IRepository<ContextImpact> contextImpactRepository,IInternalIssuesAppService internalIssuesAppService)
        {
            _internalIssuesAppService = internalIssuesAppService;
            _contextImpactRepository = contextImpactRepository;
            _contextIssueRepository = contextIssueRepository;
        }

        public ActionResult Index()
        {
            var model = new InternalIssuesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_InternalIssues_Create, AppPermissions.Pages_InternalIssues_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetInternalIssueForEditOutput getInternalIssueForEditOutput;
            List<ContextImpactDto> contextImpact = null;
            List<ContextIssueDto> contextIssueCategory = null;

            if (id.HasValue){
					getInternalIssueForEditOutput = await _internalIssuesAppService.GetInternalIssueForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getInternalIssueForEditOutput = new GetInternalIssueForEditOutput{
						InternalIssue = new CreateOrEditInternalIssueDto()
					};
				}
            contextImpact = ObjectMapper.Map<List<ContextImpactDto>>(from o in _contextImpactRepository.GetAll()
                                                                     where o.ContextIssueId == 3
                                                                     select o).ToList();
            contextIssueCategory = ObjectMapper.Map<List<ContextIssueDto>>(from o in _contextIssueRepository.GetAll()
                                                                           where o.IssueCategoryId == 3
                                                                           select o).ToList();
            var viewModel = new CreateOrEditInternalIssueViewModel()
				{
					InternalIssue = getInternalIssueForEditOutput.InternalIssue,
					IssueCategoryIssueCategoryName = getInternalIssueForEditOutput.IssueCategoryIssueCategoryName,
					InternalIssueIssueCategoryList = await _internalIssuesAppService.GetAllIssueCategoryForTableDropdown(),
                ContextImpactList = contextImpact,
                ContextIssueList = contextIssueCategory
            };

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInternalIssue(int id)
        {
			var getInternalIssueForViewDto = await _internalIssuesAppService.GetInternalIssueForView(id);

            var model = new InternalIssueViewModel()
            {
                InternalIssue = getInternalIssueForViewDto.InternalIssue
                , IssueCategoryIssueCategoryName = getInternalIssueForViewDto.IssueCategoryIssueCategoryName 

            };

            return View(model);
        }


    }
}