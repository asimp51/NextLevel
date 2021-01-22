using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEnvironmentalAspects;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Planning;
using GRC.HSE.Master.Planning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEnvironmentalAspects)]
    public class TblHSEEnvironmentalAspectsController : GRCControllerBase
    {
        private readonly ITblHSEEnvironmentalAspectsAppService _tblHSEEnvironmentalAspectsAppService;

        public TblHSEEnvironmentalAspectsController(ITblHSEEnvironmentalAspectsAppService tblHSEEnvironmentalAspectsAppService)
        {
            _tblHSEEnvironmentalAspectsAppService = tblHSEEnvironmentalAspectsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEnvironmentalAspectsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEnvironmentalAspects_Create, AppPermissions.Pages_TblHSEEnvironmentalAspects_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEnvironmentalAspectForEditOutput getTblHSEEnvironmentalAspectForEditOutput;

				if (id.HasValue){
					getTblHSEEnvironmentalAspectForEditOutput = await _tblHSEEnvironmentalAspectsAppService.GetTblHSEEnvironmentalAspectForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEnvironmentalAspectForEditOutput = new GetTblHSEEnvironmentalAspectForEditOutput{
						TblHSEEnvironmentalAspect = new CreateOrEditTblHSEEnvironmentalAspectDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEnvironmentalAspectViewModel()
				{
					TblHSEEnvironmentalAspect = getTblHSEEnvironmentalAspectForEditOutput.TblHSEEnvironmentalAspect,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEnvironmentalAspect(int id)
        {
			var getTblHSEEnvironmentalAspectForViewDto = await _tblHSEEnvironmentalAspectsAppService.GetTblHSEEnvironmentalAspectForView(id);

            var model = new TblHSEEnvironmentalAspectViewModel()
            {
                TblHSEEnvironmentalAspect = getTblHSEEnvironmentalAspectForViewDto.TblHSEEnvironmentalAspect
            };

            return View(model);
        }


    }
}