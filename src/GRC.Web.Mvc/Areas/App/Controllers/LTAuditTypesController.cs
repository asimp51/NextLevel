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
using System.Linq;
using Abp.Localization;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_LTAuditTypes)]
    public class LTAuditTypesController : GRCControllerBase
    {
        private readonly ILTAuditTypesAppService _ltAuditTypesAppService;
        private readonly ILanguageManager _languageManager;

        public LTAuditTypesController(ILanguageManager languageManager,ILTAuditTypesAppService ltAuditTypesAppService)
        {
            _ltAuditTypesAppService = ltAuditTypesAppService;
            _languageManager = languageManager;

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
            // Get all enabled languages from the system
           
            var languages  = _languageManager.GetActiveLanguages().ToList();

            LTAuditTypeDto ltAuditType;

            if (id.HasValue)
            {
                // Edit mode - load existing audit type with translations
                ltAuditType = await _ltAuditTypesAppService.GetForEdit(new EntityDto<int> { Id = id.Value });

                // Ensure all languages have a translation entry (even if empty)
                foreach (var lang in languages)
                {
                    if (!ltAuditType.Translations.Any(t => t.Language == lang.Name))
                    {
                        ltAuditType.Translations.Add(new AutidTypeTranslateDto
                        {
                            Language = lang.Name,
                            CoreId = ltAuditType.Id.Value
                        });
                    }
                }
            }
            else
            {
                // Create mode - initialize empty audit type with translation entries for all languages
                ltAuditType = new LTAuditTypeDto
                {
                    Translations = languages.Select(lang => new AutidTypeTranslateDto
                    {
                        Language = lang.Name,
                        AuditTypeName = "",
                        Description = ""
                    }).ToList()
                };
            }

            var viewModel = new CreateOrEditLTAuditTypeViewModel
            {
                LTAuditType = ltAuditType,
                Languages = languages
            };

            return PartialView("_CreateOrEditModal", viewModel);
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