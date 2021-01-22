using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSESolidWasteUnits;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.WasteManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSESolidWasteUnits)]
    public class TblHSESolidWasteUnitsController : GRCControllerBase
    {
        private readonly ITblHSESolidWasteUnitsAppService _tblHSESolidWasteUnitsAppService;

        public TblHSESolidWasteUnitsController(ITblHSESolidWasteUnitsAppService tblHSESolidWasteUnitsAppService)
        {
            _tblHSESolidWasteUnitsAppService = tblHSESolidWasteUnitsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSESolidWasteUnitsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSESolidWasteUnits_Create, AppPermissions.Pages_TblHSESolidWasteUnits_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSESolidWasteUnitForEditOutput getTblHSESolidWasteUnitForEditOutput;

				if (id.HasValue){
					getTblHSESolidWasteUnitForEditOutput = await _tblHSESolidWasteUnitsAppService.GetTblHSESolidWasteUnitForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSESolidWasteUnitForEditOutput = new GetTblHSESolidWasteUnitForEditOutput{
						TblHSESolidWasteUnit = new CreateOrEditTblHSESolidWasteUnitDto()
					};
				}

				var viewModel = new CreateOrEditTblHSESolidWasteUnitViewModel()
				{
					TblHSESolidWasteUnit = getTblHSESolidWasteUnitForEditOutput.TblHSESolidWasteUnit,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSESolidWasteUnit(int id)
        {
			var getTblHSESolidWasteUnitForViewDto = await _tblHSESolidWasteUnitsAppService.GetTblHSESolidWasteUnitForView(id);

            var model = new TblHSESolidWasteUnitViewModel()
            {
                TblHSESolidWasteUnit = getTblHSESolidWasteUnitForViewDto.TblHSESolidWasteUnit
            };

            return View(model);
        }


    }
}