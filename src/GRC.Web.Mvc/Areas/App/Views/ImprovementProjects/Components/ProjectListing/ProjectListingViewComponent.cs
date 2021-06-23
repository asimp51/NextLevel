using Abp.Domain.Repositories;
using GRC.Improvement;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.Improvement.Dtos;

namespace GRC.Web.Areas.App.Views.ImprovementProjects.Components.ProjectListing
{
    public class ObjectiveListingViewComponent : GRCViewComponent
    {
        private readonly IImprovementProjectsAppService _improvementProjectsAppService;
        public ObjectiveListingViewComponent(IImprovementProjectsAppService improvementProjectsAppService)
		{
            _improvementProjectsAppService = improvementProjectsAppService;
		
		}


		public async Task<IViewComponentResult> InvokeAsync(int count)
        {
            GetAllImprovementProjectsInput input = new GetAllImprovementProjectsInput();
            var filteredImprovementProjects =await _improvementProjectsAppService.GetAll(input);


            return View(filteredImprovementProjects);
            

        }
    }
}
