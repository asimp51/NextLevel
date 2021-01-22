using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEAirEmissionCompositions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.WasteManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEAirEmissionCompositions)]
    public class TblHSEAirEmissionCompositionsController : GRCControllerBase
    {
        private readonly ITblHSEAirEmissionCompositionsAppService _tblHSEAirEmissionCompositionsAppService;

        public TblHSEAirEmissionCompositionsController(ITblHSEAirEmissionCompositionsAppService tblHSEAirEmissionCompositionsAppService)
        {
            _tblHSEAirEmissionCompositionsAppService = tblHSEAirEmissionCompositionsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEAirEmissionCompositionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEAirEmissionCompositions_Create, AppPermissions.Pages_TblHSEAirEmissionCompositions_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEAirEmissionCompositionForEditOutput getTblHSEAirEmissionCompositionForEditOutput;

				if (id.HasValue){
					getTblHSEAirEmissionCompositionForEditOutput = await _tblHSEAirEmissionCompositionsAppService.GetTblHSEAirEmissionCompositionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEAirEmissionCompositionForEditOutput = new GetTblHSEAirEmissionCompositionForEditOutput{
						TblHSEAirEmissionComposition = new CreateOrEditTblHSEAirEmissionCompositionDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEAirEmissionCompositionViewModel()
				{
					TblHSEAirEmissionComposition = getTblHSEAirEmissionCompositionForEditOutput.TblHSEAirEmissionComposition,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEAirEmissionComposition(int id)
        {
			var getTblHSEAirEmissionCompositionForViewDto = await _tblHSEAirEmissionCompositionsAppService.GetTblHSEAirEmissionCompositionForView(id);

            var model = new TblHSEAirEmissionCompositionViewModel()
            {
                TblHSEAirEmissionComposition = getTblHSEAirEmissionCompositionForViewDto.TblHSEAirEmissionComposition
            };

            return View(model);
        }


    }
}