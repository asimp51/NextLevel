using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblPostOperationalChecks;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.FSMS.Master.PRP.Monitoring;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblPostOperationalChecks)]
    public class TblPostOperationalChecksController : GRCControllerBase
    {
        private readonly ITblPostOperationalChecksAppService _tblPostOperationalChecksAppService;

        public TblPostOperationalChecksController(ITblPostOperationalChecksAppService tblPostOperationalChecksAppService)
        {
            _tblPostOperationalChecksAppService = tblPostOperationalChecksAppService;
        }

        public ActionResult Index()
        {
            var model = new TblPostOperationalChecksViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblPostOperationalChecks_Create, AppPermissions.Pages_TblPostOperationalChecks_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblPostOperationalCheckForEditOutput getTblPostOperationalCheckForEditOutput;

				if (id.HasValue){
					getTblPostOperationalCheckForEditOutput = await _tblPostOperationalChecksAppService.GetTblPostOperationalCheckForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblPostOperationalCheckForEditOutput = new GetTblPostOperationalCheckForEditOutput{
						TblPostOperationalCheck = new CreateOrEditTblPostOperationalCheckDto()
					};
				}

				var viewModel = new CreateOrEditTblPostOperationalCheckViewModel()
				{
					TblPostOperationalCheck = getTblPostOperationalCheckForEditOutput.TblPostOperationalCheck,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblPostOperationalCheck(int id)
        {
			var getTblPostOperationalCheckForViewDto = await _tblPostOperationalChecksAppService.GetTblPostOperationalCheckForView(id);

            var model = new TblPostOperationalCheckViewModel()
            {
                TblPostOperationalCheck = getTblPostOperationalCheckForViewDto.TblPostOperationalCheck
            };

            return View(model);
        }


    }
}