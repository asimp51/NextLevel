using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSESpecialInstructions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSESpecialInstructions)]
    public class TblHSESpecialInstructionsController : GRCControllerBase
    {
        private readonly ITblHSESpecialInstructionsAppService _tblHSESpecialInstructionsAppService;

        public TblHSESpecialInstructionsController(ITblHSESpecialInstructionsAppService tblHSESpecialInstructionsAppService)
        {
            _tblHSESpecialInstructionsAppService = tblHSESpecialInstructionsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSESpecialInstructionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSESpecialInstructions_Create, AppPermissions.Pages_TblHSESpecialInstructions_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSESpecialInstructionForEditOutput getTblHSESpecialInstructionForEditOutput;

				if (id.HasValue){
					getTblHSESpecialInstructionForEditOutput = await _tblHSESpecialInstructionsAppService.GetTblHSESpecialInstructionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSESpecialInstructionForEditOutput = new GetTblHSESpecialInstructionForEditOutput{
						TblHSESpecialInstruction = new CreateOrEditTblHSESpecialInstructionDto()
					};
				}

				var viewModel = new CreateOrEditTblHSESpecialInstructionViewModel()
				{
					TblHSESpecialInstruction = getTblHSESpecialInstructionForEditOutput.TblHSESpecialInstruction,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSESpecialInstruction(int id)
        {
			var getTblHSESpecialInstructionForViewDto = await _tblHSESpecialInstructionsAppService.GetTblHSESpecialInstructionForView(id);

            var model = new TblHSESpecialInstructionViewModel()
            {
                TblHSESpecialInstruction = getTblHSESpecialInstructionForViewDto.TblHSESpecialInstruction
            };

            return View(model);
        }


    }
}