using Abp.Domain.Repositories;
using GRC.ObjectiveManagement;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.ObjectiveManagement.Dtos;

namespace GRC.Web.Areas.App.Views.Objectives.Components.ObjectiveListing
{
    public class ObjectiveListingViewComponent : GRCViewComponent
    {
        private readonly IObjectivesAppService _objectivesAppService;

        public ObjectiveListingViewComponent(IObjectivesAppService objectivesAppService)
		{
            _objectivesAppService = objectivesAppService;
		
		}


		public async Task<IViewComponentResult> InvokeAsync(int count)
        {
            GetAllObjectivesInput input = new GetAllObjectivesInput();
            var filteredImprovementProjects =await _objectivesAppService.GetAll(input);


            return View(filteredImprovementProjects);
            

        }
    }
}
