using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LTProcesses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_LTProcesses)]
    public class LTProcessesController : GRCControllerBase
    {
        private readonly ILTProcessesAppService _ltProcessesAppService;

        public LTProcessesController(ILTProcessesAppService ltProcessesAppService)
        {
            _ltProcessesAppService = ltProcessesAppService;
        }

        public ActionResult Index()
        {
            var model = new LTProcessesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_LTProcesses_Create, AppPermissions.Pages_LTProcesses_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetLTProcessForEditOutput getLTProcessForEditOutput;

				if (id.HasValue){
					getLTProcessForEditOutput = await _ltProcessesAppService.GetLTProcessForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLTProcessForEditOutput = new GetLTProcessForEditOutput{
						LTProcess = new CreateOrEditLTProcessDto()
					};
				}

				var viewModel = new CreateOrEditLTProcessViewModel()
				{
					LTProcess = getLTProcessForEditOutput.LTProcess,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewLTProcess(int id)
        {
			var getLTProcessForViewDto = await _ltProcessesAppService.GetLTProcessForView(id);

            var model = new LTProcessViewModel()
            {
                LTProcess = getLTProcessForViewDto.LTProcess
            };

            return View(model);
        }


    }
}