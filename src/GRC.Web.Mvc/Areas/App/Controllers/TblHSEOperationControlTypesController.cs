using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEOperationControlTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Planning;
using GRC.HSE.Master.Planning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEOperationControlTypes)]
    public class TblHSEOperationControlTypesController : GRCControllerBase
    {
        private readonly ITblHSEOperationControlTypesAppService _tblHSEOperationControlTypesAppService;

        public TblHSEOperationControlTypesController(ITblHSEOperationControlTypesAppService tblHSEOperationControlTypesAppService)
        {
            _tblHSEOperationControlTypesAppService = tblHSEOperationControlTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEOperationControlTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEOperationControlTypes_Create, AppPermissions.Pages_TblHSEOperationControlTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEOperationControlTypeForEditOutput getTblHSEOperationControlTypeForEditOutput;

				if (id.HasValue){
					getTblHSEOperationControlTypeForEditOutput = await _tblHSEOperationControlTypesAppService.GetTblHSEOperationControlTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEOperationControlTypeForEditOutput = new GetTblHSEOperationControlTypeForEditOutput{
						TblHSEOperationControlType = new CreateOrEditTblHSEOperationControlTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEOperationControlTypeViewModel()
				{
					TblHSEOperationControlType = getTblHSEOperationControlTypeForEditOutput.TblHSEOperationControlType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEOperationControlType(int id)
        {
			var getTblHSEOperationControlTypeForViewDto = await _tblHSEOperationControlTypesAppService.GetTblHSEOperationControlTypeForView(id);

            var model = new TblHSEOperationControlTypeViewModel()
            {
                TblHSEOperationControlType = getTblHSEOperationControlTypeForViewDto.TblHSEOperationControlType
            };

            return View(model);
        }


    }
}