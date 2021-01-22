using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblFSCompositionUnits;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.FSMS.Master.Planning;
using GRC.FSMS.Master.Planning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblFSCompositionUnits)]
    public class TblFSCompositionUnitsController : GRCControllerBase
    {
        private readonly ITblFSCompositionUnitsAppService _tblFSCompositionUnitsAppService;

        public TblFSCompositionUnitsController(ITblFSCompositionUnitsAppService tblFSCompositionUnitsAppService)
        {
            _tblFSCompositionUnitsAppService = tblFSCompositionUnitsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblFSCompositionUnitsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblFSCompositionUnits_Create, AppPermissions.Pages_TblFSCompositionUnits_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblFSCompositionUnitForEditOutput getTblFSCompositionUnitForEditOutput;

				if (id.HasValue){
					getTblFSCompositionUnitForEditOutput = await _tblFSCompositionUnitsAppService.GetTblFSCompositionUnitForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblFSCompositionUnitForEditOutput = new GetTblFSCompositionUnitForEditOutput{
						TblFSCompositionUnit = new CreateOrEditTblFSCompositionUnitDto()
					};
				}

				var viewModel = new CreateOrEditTblFSCompositionUnitViewModel()
				{
					TblFSCompositionUnit = getTblFSCompositionUnitForEditOutput.TblFSCompositionUnit,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblFSCompositionUnit(int id)
        {
			var getTblFSCompositionUnitForViewDto = await _tblFSCompositionUnitsAppService.GetTblFSCompositionUnitForView(id);

            var model = new TblFSCompositionUnitViewModel()
            {
                TblFSCompositionUnit = getTblFSCompositionUnitForViewDto.TblFSCompositionUnit
            };

            return View(model);
        }


    }
}