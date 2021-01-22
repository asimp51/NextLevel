using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEAspectConditions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Planning;
using GRC.HSE.Master.Planning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEAspectConditions)]
    public class TblHSEAspectConditionsController : GRCControllerBase
    {
        private readonly ITblHSEAspectConditionsAppService _tblHSEAspectConditionsAppService;

        public TblHSEAspectConditionsController(ITblHSEAspectConditionsAppService tblHSEAspectConditionsAppService)
        {
            _tblHSEAspectConditionsAppService = tblHSEAspectConditionsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEAspectConditionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEAspectConditions_Create, AppPermissions.Pages_TblHSEAspectConditions_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEAspectConditionForEditOutput getTblHSEAspectConditionForEditOutput;

				if (id.HasValue){
					getTblHSEAspectConditionForEditOutput = await _tblHSEAspectConditionsAppService.GetTblHSEAspectConditionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEAspectConditionForEditOutput = new GetTblHSEAspectConditionForEditOutput{
						TblHSEAspectCondition = new CreateOrEditTblHSEAspectConditionDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEAspectConditionViewModel()
				{
					TblHSEAspectCondition = getTblHSEAspectConditionForEditOutput.TblHSEAspectCondition,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEAspectCondition(int id)
        {
			var getTblHSEAspectConditionForViewDto = await _tblHSEAspectConditionsAppService.GetTblHSEAspectConditionForView(id);

            var model = new TblHSEAspectConditionViewModel()
            {
                TblHSEAspectCondition = getTblHSEAspectConditionForViewDto.TblHSEAspectCondition
            };

            return View(model);
        }


    }
}