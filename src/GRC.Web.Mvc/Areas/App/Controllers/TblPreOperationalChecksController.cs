using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblPreOperationalChecks;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.FSMS.Master.PRP.Monitoring;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblPreOperationalChecks)]
    public class TblPreOperationalChecksController : GRCControllerBase
    {
        private readonly ITblPreOperationalChecksAppService _tblPreOperationalChecksAppService;

        public TblPreOperationalChecksController(ITblPreOperationalChecksAppService tblPreOperationalChecksAppService)
        {
            _tblPreOperationalChecksAppService = tblPreOperationalChecksAppService;
        }

        public ActionResult Index()
        {
            var model = new TblPreOperationalChecksViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblPreOperationalChecks_Create, AppPermissions.Pages_TblPreOperationalChecks_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblPreOperationalCheckForEditOutput getTblPreOperationalCheckForEditOutput;

				if (id.HasValue){
					getTblPreOperationalCheckForEditOutput = await _tblPreOperationalChecksAppService.GetTblPreOperationalCheckForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblPreOperationalCheckForEditOutput = new GetTblPreOperationalCheckForEditOutput{
						TblPreOperationalCheck = new CreateOrEditTblPreOperationalCheckDto()
					};
				}

				var viewModel = new CreateOrEditTblPreOperationalCheckViewModel()
				{
					TblPreOperationalCheck = getTblPreOperationalCheckForEditOutput.TblPreOperationalCheck,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblPreOperationalCheck(int id)
        {
			var getTblPreOperationalCheckForViewDto = await _tblPreOperationalChecksAppService.GetTblPreOperationalCheckForView(id);

            var model = new TblPreOperationalCheckViewModel()
            {
                TblPreOperationalCheck = getTblPreOperationalCheckForViewDto.TblPreOperationalCheck
            };

            return View(model);
        }


    }
}