using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Consequences;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Consequences)]
    public class ConsequencesController : GRCControllerBase
    {
        private readonly IConsequencesAppService _consequencesAppService;

        public ConsequencesController(IConsequencesAppService consequencesAppService)
        {
            _consequencesAppService = consequencesAppService;
        }

        public ActionResult Index()
        {
            var model = new ConsequencesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Consequences_Create, AppPermissions.Pages_Consequences_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetConsequenceForEditOutput getConsequenceForEditOutput;

				if (id.HasValue){
					getConsequenceForEditOutput = await _consequencesAppService.GetConsequenceForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getConsequenceForEditOutput = new GetConsequenceForEditOutput{
						Consequence = new CreateOrEditConsequenceDto()
					};
				}

				var viewModel = new CreateOrEditConsequenceViewModel()
				{
					Consequence = getConsequenceForEditOutput.Consequence,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewConsequence(int id)
        {
			var getConsequenceForViewDto = await _consequencesAppService.GetConsequenceForView(id);

            var model = new ConsequenceViewModel()
            {
                Consequence = getConsequenceForViewDto.Consequence
            };

            return View(model);
        }


    }
}