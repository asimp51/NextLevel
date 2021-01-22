using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEAirEmissionUnits;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.WasteManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEAirEmissionUnits)]
    public class TblHSEAirEmissionUnitsController : GRCControllerBase
    {
        private readonly ITblHSEAirEmissionUnitsAppService _tblHSEAirEmissionUnitsAppService;

        public TblHSEAirEmissionUnitsController(ITblHSEAirEmissionUnitsAppService tblHSEAirEmissionUnitsAppService)
        {
            _tblHSEAirEmissionUnitsAppService = tblHSEAirEmissionUnitsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEAirEmissionUnitsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEAirEmissionUnits_Create, AppPermissions.Pages_TblHSEAirEmissionUnits_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEAirEmissionUnitForEditOutput getTblHSEAirEmissionUnitForEditOutput;

				if (id.HasValue){
					getTblHSEAirEmissionUnitForEditOutput = await _tblHSEAirEmissionUnitsAppService.GetTblHSEAirEmissionUnitForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEAirEmissionUnitForEditOutput = new GetTblHSEAirEmissionUnitForEditOutput{
						TblHSEAirEmissionUnit = new CreateOrEditTblHSEAirEmissionUnitDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEAirEmissionUnitViewModel()
				{
					TblHSEAirEmissionUnit = getTblHSEAirEmissionUnitForEditOutput.TblHSEAirEmissionUnit,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEAirEmissionUnit(int id)
        {
			var getTblHSEAirEmissionUnitForViewDto = await _tblHSEAirEmissionUnitsAppService.GetTblHSEAirEmissionUnitForView(id);

            var model = new TblHSEAirEmissionUnitViewModel()
            {
                TblHSEAirEmissionUnit = getTblHSEAirEmissionUnitForViewDto.TblHSEAirEmissionUnit
            };

            return View(model);
        }


    }
}