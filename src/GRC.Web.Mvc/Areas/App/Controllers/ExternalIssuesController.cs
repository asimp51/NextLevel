using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ExternalIssues;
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
    [AbpMvcAuthorize(AppPermissions.Pages_ExternalIssues)]
    public class ExternalIssuesController : GRCControllerBase
    {
        private readonly IExternalIssuesAppService _externalIssuesAppService;
        private readonly IRepository<ContextImpact> _contextImpactRepository;
        private readonly IRepository<ContextIssue> _contextIssueRepository;


        public ExternalIssuesController(IRepository<ContextIssue> contextIssueRepository,IRepository<ContextImpact> contextImpactRepository,IExternalIssuesAppService externalIssuesAppService)
        {
            _externalIssuesAppService = externalIssuesAppService;
            _contextImpactRepository = contextImpactRepository;
            _contextIssueRepository = contextIssueRepository;
        }

        public ActionResult Index()
        {
            var model = new ExternalIssuesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ExternalIssues_Create, AppPermissions.Pages_ExternalIssues_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetExternalIssueForEditOutput getExternalIssueForEditOutput;
            List<ContextImpactDto> contextImpact = null;
            List<ContextIssueDto> contextIssueCategory = null;
            if (id.HasValue){
					getExternalIssueForEditOutput = await _externalIssuesAppService.GetExternalIssueForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getExternalIssueForEditOutput = new GetExternalIssueForEditOutput{
						ExternalIssue = new CreateOrEditExternalIssueDto()
					};
				}
            contextImpact = ObjectMapper.Map<List<ContextImpactDto>>(from o in _contextImpactRepository.GetAll()
                                                                     where o.ContextIssueId == 4
                                                                     select o).ToList();
            contextIssueCategory = ObjectMapper.Map<List<ContextIssueDto>>(from o in _contextIssueRepository.GetAll()
                                                                     where o.IssueCategoryId == 4
                                                                     select o).ToList();
            var viewModel = new CreateOrEditExternalIssueViewModel()
				{
					ExternalIssue = getExternalIssueForEditOutput.ExternalIssue,
					IssueCategoryIssueCategoryName = getExternalIssueForEditOutput.IssueCategoryIssueCategoryName,
					ExternalIssueIssueCategoryList = await _externalIssuesAppService.GetAllIssueCategoryForTableDropdown(),
                ContextImpactList = contextImpact,
                ContextIssueList= contextIssueCategory
            };

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewExternalIssue(int id)
        {
			var getExternalIssueForViewDto = await _externalIssuesAppService.GetExternalIssueForView(id);

            var model = new ExternalIssueViewModel()
            {
                ExternalIssue = getExternalIssueForViewDto.ExternalIssue
                , IssueCategoryIssueCategoryName = getExternalIssueForViewDto.IssueCategoryIssueCategoryName 

            };

            return View(model);
        }


    }
}