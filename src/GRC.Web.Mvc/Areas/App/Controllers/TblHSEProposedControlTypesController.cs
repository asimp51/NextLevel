using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEProposedControlTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Planning;
using GRC.HSE.Master.Planning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEProposedControlTypes)]
    public class TblHSEProposedControlTypesController : GRCControllerBase
    {
        private readonly ITblHSEProposedControlTypesAppService _tblHSEProposedControlTypesAppService;

        public TblHSEProposedControlTypesController(ITblHSEProposedControlTypesAppService tblHSEProposedControlTypesAppService)
        {
            _tblHSEProposedControlTypesAppService = tblHSEProposedControlTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEProposedControlTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEProposedControlTypes_Create, AppPermissions.Pages_TblHSEProposedControlTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEProposedControlTypeForEditOutput getTblHSEProposedControlTypeForEditOutput;

				if (id.HasValue){
					getTblHSEProposedControlTypeForEditOutput = await _tblHSEProposedControlTypesAppService.GetTblHSEProposedControlTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEProposedControlTypeForEditOutput = new GetTblHSEProposedControlTypeForEditOutput{
						TblHSEProposedControlType = new CreateOrEditTblHSEProposedControlTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEProposedControlTypeViewModel()
				{
					TblHSEProposedControlType = getTblHSEProposedControlTypeForEditOutput.TblHSEProposedControlType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEProposedControlType(int id)
        {
			var getTblHSEProposedControlTypeForViewDto = await _tblHSEProposedControlTypesAppService.GetTblHSEProposedControlTypeForView(id);

            var model = new TblHSEProposedControlTypeViewModel()
            {
                TblHSEProposedControlType = getTblHSEProposedControlTypeForViewDto.TblHSEProposedControlType
            };

            return View(model);
        }


    }
}