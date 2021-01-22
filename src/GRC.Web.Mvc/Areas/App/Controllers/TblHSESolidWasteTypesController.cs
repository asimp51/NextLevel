using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSESolidWasteTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.WasteManagement;
using GRC.HSE.Master.WasteManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSESolidWasteTypes)]
    public class TblHSESolidWasteTypesController : GRCControllerBase
    {
        private readonly ITblHSESolidWasteTypesAppService _tblHSESolidWasteTypesAppService;

        public TblHSESolidWasteTypesController(ITblHSESolidWasteTypesAppService tblHSESolidWasteTypesAppService)
        {
            _tblHSESolidWasteTypesAppService = tblHSESolidWasteTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSESolidWasteTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSESolidWasteTypes_Create, AppPermissions.Pages_TblHSESolidWasteTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSESolidWasteTypeForEditOutput getTblHSESolidWasteTypeForEditOutput;

				if (id.HasValue){
					getTblHSESolidWasteTypeForEditOutput = await _tblHSESolidWasteTypesAppService.GetTblHSESolidWasteTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSESolidWasteTypeForEditOutput = new GetTblHSESolidWasteTypeForEditOutput{
						TblHSESolidWasteType = new CreateOrEditTblHSESolidWasteTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblHSESolidWasteTypeViewModel()
				{
					TblHSESolidWasteType = getTblHSESolidWasteTypeForEditOutput.TblHSESolidWasteType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSESolidWasteType(int id)
        {
			var getTblHSESolidWasteTypeForViewDto = await _tblHSESolidWasteTypesAppService.GetTblHSESolidWasteTypeForView(id);

            var model = new TblHSESolidWasteTypeViewModel()
            {
                TblHSESolidWasteType = getTblHSESolidWasteTypeForViewDto.TblHSESolidWasteType
            };

            return View(model);
        }


    }
}