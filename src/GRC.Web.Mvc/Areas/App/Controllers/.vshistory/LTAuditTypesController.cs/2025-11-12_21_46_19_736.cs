using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LTAuditTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_LTAuditTypes)]
    public class LTAuditTypesController : GRCControllerBase
    {
        private readonly ILTAuditTypesAppService _ltAuditTypesAppService;

        public LTAuditTypesController(ILTAuditTypesAppService ltAuditTypesAppService)
        {
            _ltAuditTypesAppService = ltAuditTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new LTAuditTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_Administration_LTAuditTypes_Create, AppPermissions.Pages_Administration_LTAuditTypes_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetLTAuditTypeForEditOutput getLTAuditTypeForEditOutput;

//				if (id.HasValue){
//					getLTAuditTypeForEditOutput = await _ltAuditTypesAppService.GetLTAuditTypeForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getLTAuditTypeForEditOutput = new GetLTAuditTypeForEditOutput{
//						LTAuditType = new CreateOrEditLTAuditTypeDto()
//					};
//				}

//				var viewModel = new CreateOrEditLTAuditTypeViewModel()
//				{
//					LTAuditType = getLTAuditTypeForEditOutput.LTAuditType,                
//				};

//				return View(viewModel);
//			}

        public async Task<ActionResult> CreateOrEditModal(int? id)
        {
            LTAuditTypeDto output;

            if (id.HasValue)
            {
                output = await _ltAuditTypesAppService.GetForEdit(new EntityDto<int> { Id = id.Value });
            }
            else
            {
                output = new LTAuditTypeDto
                {
                    Translations = new System.Collections.Generic.List<AutidTypeTranslateDto>
                    {
                        new AutidTypeTranslateDto { Language = "en" },
                        new AutidTypeTranslateDto { Language = "ar" }
                        // Add more default languages as needed
                    }
                };
            }

            return View("_CreateOrEditModal", output);
        }

        public async Task<ActionResult> ViewLTAuditType(int id)
        {
			var getLTAuditTypeForViewDto = await _ltAuditTypesAppService.GetLTAuditTypeForView(id);

            var model = new LTAuditTypeViewModel()
            {
                LTAuditType = getLTAuditTypeForViewDto.LTAuditType
            };

            return View(model);
        }


    }
}