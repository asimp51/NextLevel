using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEWorkPermitTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEWorkPermitTypes)]
    public class TblHSEWorkPermitTypesController : GRCControllerBase
    {
        private readonly ITblHSEWorkPermitTypesAppService _tblHSEWorkPermitTypesAppService;

        public TblHSEWorkPermitTypesController(ITblHSEWorkPermitTypesAppService tblHSEWorkPermitTypesAppService)
        {
            _tblHSEWorkPermitTypesAppService = tblHSEWorkPermitTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEWorkPermitTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEWorkPermitTypes_Create, AppPermissions.Pages_TblHSEWorkPermitTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEWorkPermitTypeForEditOutput getTblHSEWorkPermitTypeForEditOutput;

				if (id.HasValue){
					getTblHSEWorkPermitTypeForEditOutput = await _tblHSEWorkPermitTypesAppService.GetTblHSEWorkPermitTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEWorkPermitTypeForEditOutput = new GetTblHSEWorkPermitTypeForEditOutput{
						TblHSEWorkPermitType = new CreateOrEditTblHSEWorkPermitTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEWorkPermitTypeViewModel()
				{
					TblHSEWorkPermitType = getTblHSEWorkPermitTypeForEditOutput.TblHSEWorkPermitType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEWorkPermitType(int id)
        {
			var getTblHSEWorkPermitTypeForViewDto = await _tblHSEWorkPermitTypesAppService.GetTblHSEWorkPermitTypeForView(id);

            var model = new TblHSEWorkPermitTypeViewModel()
            {
                TblHSEWorkPermitType = getTblHSEWorkPermitTypeForViewDto.TblHSEWorkPermitType
            };

            return View(model);
        }


    }
}