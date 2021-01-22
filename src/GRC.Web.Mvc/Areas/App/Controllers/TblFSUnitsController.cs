using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblFSUnits;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.FSMS.Master.Recal;
using GRC.FSMS.Master.Recal.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblFSUnits)]
    public class TblFSUnitsController : GRCControllerBase
    {
        private readonly ITblFSUnitsAppService _tblFSUnitsAppService;

        public TblFSUnitsController(ITblFSUnitsAppService tblFSUnitsAppService)
        {
            _tblFSUnitsAppService = tblFSUnitsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblFSUnitsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblFSUnits_Create, AppPermissions.Pages_TblFSUnits_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblFSUnitForEditOutput getTblFSUnitForEditOutput;

				if (id.HasValue){
					getTblFSUnitForEditOutput = await _tblFSUnitsAppService.GetTblFSUnitForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblFSUnitForEditOutput = new GetTblFSUnitForEditOutput{
						TblFSUnit = new CreateOrEditTblFSUnitDto()
					};
				}

				var viewModel = new CreateOrEditTblFSUnitViewModel()
				{
					TblFSUnit = getTblFSUnitForEditOutput.TblFSUnit,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblFSUnit(int id)
        {
			var getTblFSUnitForViewDto = await _tblFSUnitsAppService.GetTblFSUnitForView(id);

            var model = new TblFSUnitViewModel()
            {
                TblFSUnit = getTblFSUnitForViewDto.TblFSUnit
            };

            return View(model);
        }


    }
}