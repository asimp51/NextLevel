using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LegendKeys;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_LegendKeys)]
    public class LegendKeysController : GRCControllerBase
    {
        private readonly ILegendKeysAppService _legendKeysAppService;

        public LegendKeysController(ILegendKeysAppService legendKeysAppService)
        {
            _legendKeysAppService = legendKeysAppService;
        }

        public ActionResult Index()
        {
            var model = new LegendKeysViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_LegendKeys_Create, AppPermissions.Pages_LegendKeys_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetLegendKeyForEditOutput getLegendKeyForEditOutput;

				if (id.HasValue){
					getLegendKeyForEditOutput = await _legendKeysAppService.GetLegendKeyForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLegendKeyForEditOutput = new GetLegendKeyForEditOutput{
						LegendKey = new CreateOrEditLegendKeyDto()
					};
				}

				var viewModel = new CreateOrEditLegendKeyViewModel()
				{
					LegendKey = getLegendKeyForEditOutput.LegendKey,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewLegendKey(int id)
        {
			var getLegendKeyForViewDto = await _legendKeysAppService.GetLegendKeyForView(id);

            var model = new LegendKeyViewModel()
            {
                LegendKey = getLegendKeyForViewDto.LegendKey
            };

            return View(model);
        }


    }
}