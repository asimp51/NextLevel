using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEMSDSTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEMSDSTypes)]
    public class TblHSEMSDSTypesController : GRCControllerBase
    {
        private readonly ITblHSEMSDSTypesAppService _tblHSEMSDSTypesAppService;

        public TblHSEMSDSTypesController(ITblHSEMSDSTypesAppService tblHSEMSDSTypesAppService)
        {
            _tblHSEMSDSTypesAppService = tblHSEMSDSTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEMSDSTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEMSDSTypes_Create, AppPermissions.Pages_TblHSEMSDSTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEMSDSTypeForEditOutput getTblHSEMSDSTypeForEditOutput;

				if (id.HasValue){
					getTblHSEMSDSTypeForEditOutput = await _tblHSEMSDSTypesAppService.GetTblHSEMSDSTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEMSDSTypeForEditOutput = new GetTblHSEMSDSTypeForEditOutput{
						TblHSEMSDSType = new CreateOrEditTblHSEMSDSTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEMSDSTypeViewModel()
				{
					TblHSEMSDSType = getTblHSEMSDSTypeForEditOutput.TblHSEMSDSType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEMSDSType(int id)
        {
			var getTblHSEMSDSTypeForViewDto = await _tblHSEMSDSTypesAppService.GetTblHSEMSDSTypeForView(id);

            var model = new TblHSEMSDSTypeViewModel()
            {
                TblHSEMSDSType = getTblHSEMSDSTypeForViewDto.TblHSEMSDSType
            };

            return View(model);
        }


    }
}