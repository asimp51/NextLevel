using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEAspectSituations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Planning;
using GRC.HSE.Master.Planning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEAspectSituations)]
    public class TblHSEAspectSituationsController : GRCControllerBase
    {
        private readonly ITblHSEAspectSituationsAppService _tblHSEAspectSituationsAppService;

        public TblHSEAspectSituationsController(ITblHSEAspectSituationsAppService tblHSEAspectSituationsAppService)
        {
            _tblHSEAspectSituationsAppService = tblHSEAspectSituationsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEAspectSituationsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEAspectSituations_Create, AppPermissions.Pages_TblHSEAspectSituations_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEAspectSituationForEditOutput getTblHSEAspectSituationForEditOutput;

				if (id.HasValue){
					getTblHSEAspectSituationForEditOutput = await _tblHSEAspectSituationsAppService.GetTblHSEAspectSituationForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEAspectSituationForEditOutput = new GetTblHSEAspectSituationForEditOutput{
						TblHSEAspectSituation = new CreateOrEditTblHSEAspectSituationDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEAspectSituationViewModel()
				{
					TblHSEAspectSituation = getTblHSEAspectSituationForEditOutput.TblHSEAspectSituation,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEAspectSituation(int id)
        {
			var getTblHSEAspectSituationForViewDto = await _tblHSEAspectSituationsAppService.GetTblHSEAspectSituationForView(id);

            var model = new TblHSEAspectSituationViewModel()
            {
                TblHSEAspectSituation = getTblHSEAspectSituationForViewDto.TblHSEAspectSituation
            };

            return View(model);
        }


    }
}