using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Likelihoods;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Likelihoods)]
    public class LikelihoodsController : GRCControllerBase
    {
        private readonly ILikelihoodsAppService _likelihoodsAppService;

        public LikelihoodsController(ILikelihoodsAppService likelihoodsAppService)
        {
            _likelihoodsAppService = likelihoodsAppService;
        }

        public ActionResult Index()
        {
            var model = new LikelihoodsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Likelihoods_Create, AppPermissions.Pages_Likelihoods_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetLikelihoodForEditOutput getLikelihoodForEditOutput;

				if (id.HasValue){
					getLikelihoodForEditOutput = await _likelihoodsAppService.GetLikelihoodForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLikelihoodForEditOutput = new GetLikelihoodForEditOutput{
						Likelihood = new CreateOrEditLikelihoodDto()
					};
				}

				var viewModel = new CreateOrEditLikelihoodViewModel()
				{
					Likelihood = getLikelihoodForEditOutput.Likelihood,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewLikelihood(int id)
        {
			var getLikelihoodForViewDto = await _likelihoodsAppService.GetLikelihoodForView(id);

            var model = new LikelihoodViewModel()
            {
                Likelihood = getLikelihoodForViewDto.Likelihood
            };

            return View(model);
        }


    }
}