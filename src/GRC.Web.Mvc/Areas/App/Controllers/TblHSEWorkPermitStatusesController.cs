using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEWorkPermitStatuses;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEWorkPermitStatuses)]
    public class TblHSEWorkPermitStatusesController : GRCControllerBase
    {
        private readonly ITblHSEWorkPermitStatusesAppService _tblHSEWorkPermitStatusesAppService;

        public TblHSEWorkPermitStatusesController(ITblHSEWorkPermitStatusesAppService tblHSEWorkPermitStatusesAppService)
        {
            _tblHSEWorkPermitStatusesAppService = tblHSEWorkPermitStatusesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEWorkPermitStatusesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEWorkPermitStatuses_Create, AppPermissions.Pages_TblHSEWorkPermitStatuses_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEWorkPermitStatusForEditOutput getTblHSEWorkPermitStatusForEditOutput;

				if (id.HasValue){
					getTblHSEWorkPermitStatusForEditOutput = await _tblHSEWorkPermitStatusesAppService.GetTblHSEWorkPermitStatusForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEWorkPermitStatusForEditOutput = new GetTblHSEWorkPermitStatusForEditOutput{
						TblHSEWorkPermitStatus = new CreateOrEditTblHSEWorkPermitStatusDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEWorkPermitStatusViewModel()
				{
					TblHSEWorkPermitStatus = getTblHSEWorkPermitStatusForEditOutput.TblHSEWorkPermitStatus,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEWorkPermitStatus(int id)
        {
			var getTblHSEWorkPermitStatusForViewDto = await _tblHSEWorkPermitStatusesAppService.GetTblHSEWorkPermitStatusForView(id);

            var model = new TblHSEWorkPermitStatusViewModel()
            {
                TblHSEWorkPermitStatus = getTblHSEWorkPermitStatusForViewDto.TblHSEWorkPermitStatus
            };

            return View(model);
        }


    }
}