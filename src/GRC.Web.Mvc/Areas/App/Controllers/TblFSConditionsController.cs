using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblFSConditions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblFSConditions)]
    public class TblFSConditionsController : GRCControllerBase
    {
        private readonly ITblFSConditionsAppService _tblFSConditionsAppService;

        public TblFSConditionsController(ITblFSConditionsAppService tblFSConditionsAppService)
        {
            _tblFSConditionsAppService = tblFSConditionsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblFSConditionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblFSConditions_Create, AppPermissions.Pages_TblFSConditions_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblFSConditionForEditOutput getTblFSConditionForEditOutput;

				if (id.HasValue){
					getTblFSConditionForEditOutput = await _tblFSConditionsAppService.GetTblFSConditionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblFSConditionForEditOutput = new GetTblFSConditionForEditOutput{
						TblFSCondition = new CreateOrEditTblFSConditionDto()
					};
				}

				var viewModel = new CreateOrEditTblFSConditionViewModel()
				{
					TblFSCondition = getTblFSConditionForEditOutput.TblFSCondition,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblFSCondition(int id)
        {
			var getTblFSConditionForViewDto = await _tblFSConditionsAppService.GetTblFSConditionForView(id);

            var model = new TblFSConditionViewModel()
            {
                TblFSCondition = getTblFSConditionForViewDto.TblFSCondition
            };

            return View(model);
        }


    }
}