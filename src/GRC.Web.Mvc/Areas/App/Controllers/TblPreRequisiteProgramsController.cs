using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblPreRequisitePrograms;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.FSMS.Master.PRP.Monitoring;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblPreRequisitePrograms)]
    public class TblPreRequisiteProgramsController : GRCControllerBase
    {
        private readonly ITblPreRequisiteProgramsAppService _tblPreRequisiteProgramsAppService;

        public TblPreRequisiteProgramsController(ITblPreRequisiteProgramsAppService tblPreRequisiteProgramsAppService)
        {
            _tblPreRequisiteProgramsAppService = tblPreRequisiteProgramsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblPreRequisiteProgramsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblPreRequisitePrograms_Create, AppPermissions.Pages_TblPreRequisitePrograms_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblPreRequisiteProgramForEditOutput getTblPreRequisiteProgramForEditOutput;

				if (id.HasValue){
					getTblPreRequisiteProgramForEditOutput = await _tblPreRequisiteProgramsAppService.GetTblPreRequisiteProgramForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblPreRequisiteProgramForEditOutput = new GetTblPreRequisiteProgramForEditOutput{
						TblPreRequisiteProgram = new CreateOrEditTblPreRequisiteProgramDto()
					};
				}

				var viewModel = new CreateOrEditTblPreRequisiteProgramViewModel()
				{
					TblPreRequisiteProgram = getTblPreRequisiteProgramForEditOutput.TblPreRequisiteProgram,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblPreRequisiteProgram(int id)
        {
			var getTblPreRequisiteProgramForViewDto = await _tblPreRequisiteProgramsAppService.GetTblPreRequisiteProgramForView(id);

            var model = new TblPreRequisiteProgramViewModel()
            {
                TblPreRequisiteProgram = getTblPreRequisiteProgramForViewDto.TblPreRequisiteProgram
            };

            return View(model);
        }


    }
}