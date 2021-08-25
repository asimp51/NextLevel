using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Testers;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Test;
using GRC.Test.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Testers)]
    public class TestersController : GRCControllerBase
    {
        private readonly ITestersAppService _testersAppService;

        public TestersController(ITestersAppService testersAppService)
        {
            _testersAppService = testersAppService;
        }

        public ActionResult Index()
        {
            var model = new TestersViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Testers_Create, AppPermissions.Pages_Testers_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTesterForEditOutput getTesterForEditOutput;

				if (id.HasValue){
					getTesterForEditOutput = await _testersAppService.GetTesterForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTesterForEditOutput = new GetTesterForEditOutput{
						Tester = new CreateOrEditTesterDto()
					};
				}

				var viewModel = new CreateOrEditTesterViewModel()
				{
					Tester = getTesterForEditOutput.Tester,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTester(int id)
        {
			var getTesterForViewDto = await _testersAppService.GetTesterForView(id);

            var model = new TesterViewModel()
            {
                Tester = getTesterForViewDto.Tester
            };

            return View(model);
        }


    }
}