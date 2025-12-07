using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.LTAuditCriterias;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias)]
    public class LTAuditCriteriasController : GRCControllerBase
    {
        private readonly ILTAuditCriteriasAppService _ltAuditCriteriasAppService;

        public LTAuditCriteriasController(ILTAuditCriteriasAppService ltAuditCriteriasAppService)
        {
            _ltAuditCriteriasAppService = ltAuditCriteriasAppService;
        }

        public ActionResult Index()
        {
            var model = new LTAuditCriteriasViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias_Create, AppPermissions.Pages_Administration_LTAuditCriterias_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetLTAuditCriteriaForEditOutput getLTAuditCriteriaForEditOutput;

				if (id.HasValue){
					getLTAuditCriteriaForEditOutput = await _ltAuditCriteriasAppService.GetLTAuditCriteriaForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getLTAuditCriteriaForEditOutput = new GetLTAuditCriteriaForEditOutput{
						LTAuditCriteria = new CreateOrEditLTAuditCriteriaDto()
					};
				}

				var viewModel = new CreateOrEditLTAuditCriteriaViewModel()
				{
					LTAuditCriteria = getLTAuditCriteriaForEditOutput.LTAuditCriteria,
					//LTAuditCriteriaLTAuditTypeList = await _ltAuditCriteriasAppService.GetAllLTAuditTypeForTableDropdown(),                
				};

				return View(viewModel);
			}

		[AbpMvcAuthorize(AppPermissions.Pages_Administration_LTAuditCriterias_Create, AppPermissions.Pages_Administration_LTAuditCriterias_Edit)]
		public async Task<PartialViewResult> CreateOrEditModal(int? id)
		{
			GetLTAuditCriteriaForEditOutput getLTAuditCriteriaForEditOutput;

			if (id.HasValue)
			{
				getLTAuditCriteriaForEditOutput = await _ltAuditCriteriasAppService.GetLTAuditCriteriaForEdit(new EntityDto { Id = (int)id });
			}
			else
			{
				getLTAuditCriteriaForEditOutput = new GetLTAuditCriteriaForEditOutput
				{
					LTAuditCriteria = new CreateOrEditLTAuditCriteriaDto()
				};
			}

			var viewModel = new CreateOrEditLTAuditCriteriaViewModel()
			{
				LTAuditCriteria = getLTAuditCriteriaForEditOutput.LTAuditCriteria,
				LTAuditCriteriaLTAuditTypeList = await _ltAuditCriteriasAppService.GetAllLTAuditTypeForTableDropdown(),
			};


			return PartialView("_CreateOrEditModal", viewModel);
		}

		public async Task<ActionResult> ViewLTAuditCriteria(int id)
        {
			var getLTAuditCriteriaForViewDto = await _ltAuditCriteriasAppService.GetLTAuditCriteriaForView(id);

            var model = new LTAuditCriteriaViewModel()
            {
                LTAuditCriteria = getLTAuditCriteriaForViewDto.LTAuditCriteria
                , LTAuditTypeAuditTypeName = getLTAuditCriteriaForViewDto.LTAuditTypeAuditTypeName 

            };

            return View(model);
        }


    }
}