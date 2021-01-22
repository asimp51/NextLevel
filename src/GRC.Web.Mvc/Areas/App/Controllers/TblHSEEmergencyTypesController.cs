using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmergencyTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyTypes)]
    public class TblHSEEmergencyTypesController : GRCControllerBase
    {
        private readonly ITblHSEEmergencyTypesAppService _tblHSEEmergencyTypesAppService;

        public TblHSEEmergencyTypesController(ITblHSEEmergencyTypesAppService tblHSEEmergencyTypesAppService)
        {
            _tblHSEEmergencyTypesAppService = tblHSEEmergencyTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmergencyTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyTypes_Create, AppPermissions.Pages_TblHSEEmergencyTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmergencyTypeForEditOutput getTblHSEEmergencyTypeForEditOutput;

				if (id.HasValue){
					getTblHSEEmergencyTypeForEditOutput = await _tblHSEEmergencyTypesAppService.GetTblHSEEmergencyTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmergencyTypeForEditOutput = new GetTblHSEEmergencyTypeForEditOutput{
						TblHSEEmergencyType = new CreateOrEditTblHSEEmergencyTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmergencyTypeViewModel()
				{
					TblHSEEmergencyType = getTblHSEEmergencyTypeForEditOutput.TblHSEEmergencyType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmergencyType(int id)
        {
			var getTblHSEEmergencyTypeForViewDto = await _tblHSEEmergencyTypesAppService.GetTblHSEEmergencyTypeForView(id);

            var model = new TblHSEEmergencyTypeViewModel()
            {
                TblHSEEmergencyType = getTblHSEEmergencyTypeForViewDto.TblHSEEmergencyType
            };

            return View(model);
        }


    }
}