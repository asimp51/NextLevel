using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmergencyControlTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyControlTypes)]
    public class TblHSEEmergencyControlTypesController : GRCControllerBase
    {
        private readonly ITblHSEEmergencyControlTypesAppService _tblHSEEmergencyControlTypesAppService;

        public TblHSEEmergencyControlTypesController(ITblHSEEmergencyControlTypesAppService tblHSEEmergencyControlTypesAppService)
        {
            _tblHSEEmergencyControlTypesAppService = tblHSEEmergencyControlTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmergencyControlTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyControlTypes_Create, AppPermissions.Pages_TblHSEEmergencyControlTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmergencyControlTypeForEditOutput getTblHSEEmergencyControlTypeForEditOutput;

				if (id.HasValue){
					getTblHSEEmergencyControlTypeForEditOutput = await _tblHSEEmergencyControlTypesAppService.GetTblHSEEmergencyControlTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmergencyControlTypeForEditOutput = new GetTblHSEEmergencyControlTypeForEditOutput{
						TblHSEEmergencyControlType = new CreateOrEditTblHSEEmergencyControlTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmergencyControlTypeViewModel()
				{
					TblHSEEmergencyControlType = getTblHSEEmergencyControlTypeForEditOutput.TblHSEEmergencyControlType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmergencyControlType(int id)
        {
			var getTblHSEEmergencyControlTypeForViewDto = await _tblHSEEmergencyControlTypesAppService.GetTblHSEEmergencyControlTypeForView(id);

            var model = new TblHSEEmergencyControlTypeViewModel()
            {
                TblHSEEmergencyControlType = getTblHSEEmergencyControlTypeForViewDto.TblHSEEmergencyControlType
            };

            return View(model);
        }


    }
}