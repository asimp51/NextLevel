using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEWaterWasteCompositions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.WasteManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEWaterWasteCompositions)]
    public class TblHSEWaterWasteCompositionsController : GRCControllerBase
    {
        private readonly ITblHSEWaterWasteCompositionsAppService _tblHSEWaterWasteCompositionsAppService;

        public TblHSEWaterWasteCompositionsController(ITblHSEWaterWasteCompositionsAppService tblHSEWaterWasteCompositionsAppService)
        {
            _tblHSEWaterWasteCompositionsAppService = tblHSEWaterWasteCompositionsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEWaterWasteCompositionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEWaterWasteCompositions_Create, AppPermissions.Pages_TblHSEWaterWasteCompositions_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEWaterWasteCompositionForEditOutput getTblHSEWaterWasteCompositionForEditOutput;

				if (id.HasValue){
					getTblHSEWaterWasteCompositionForEditOutput = await _tblHSEWaterWasteCompositionsAppService.GetTblHSEWaterWasteCompositionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEWaterWasteCompositionForEditOutput = new GetTblHSEWaterWasteCompositionForEditOutput{
						TblHSEWaterWasteComposition = new CreateOrEditTblHSEWaterWasteCompositionDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEWaterWasteCompositionViewModel()
				{
					TblHSEWaterWasteComposition = getTblHSEWaterWasteCompositionForEditOutput.TblHSEWaterWasteComposition,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEWaterWasteComposition(int id)
        {
			var getTblHSEWaterWasteCompositionForViewDto = await _tblHSEWaterWasteCompositionsAppService.GetTblHSEWaterWasteCompositionForView(id);

            var model = new TblHSEWaterWasteCompositionViewModel()
            {
                TblHSEWaterWasteComposition = getTblHSEWaterWasteCompositionForViewDto.TblHSEWaterWasteComposition
            };

            return View(model);
        }


    }
}