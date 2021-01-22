using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEAspectSources;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Planning;
using GRC.HSE.Master.Planning.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEAspectSources)]
    public class TblHSEAspectSourcesController : GRCControllerBase
    {
        private readonly ITblHSEAspectSourcesAppService _tblHSEAspectSourcesAppService;

        public TblHSEAspectSourcesController(ITblHSEAspectSourcesAppService tblHSEAspectSourcesAppService)
        {
            _tblHSEAspectSourcesAppService = tblHSEAspectSourcesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEAspectSourcesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEAspectSources_Create, AppPermissions.Pages_TblHSEAspectSources_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEAspectSourceForEditOutput getTblHSEAspectSourceForEditOutput;

				if (id.HasValue){
					getTblHSEAspectSourceForEditOutput = await _tblHSEAspectSourcesAppService.GetTblHSEAspectSourceForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEAspectSourceForEditOutput = new GetTblHSEAspectSourceForEditOutput{
						TblHSEAspectSource = new CreateOrEditTblHSEAspectSourceDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEAspectSourceViewModel()
				{
					TblHSEAspectSource = getTblHSEAspectSourceForEditOutput.TblHSEAspectSource,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEAspectSource(int id)
        {
			var getTblHSEAspectSourceForViewDto = await _tblHSEAspectSourcesAppService.GetTblHSEAspectSourceForView(id);

            var model = new TblHSEAspectSourceViewModel()
            {
                TblHSEAspectSource = getTblHSEAspectSourceForViewDto.TblHSEAspectSource
            };

            return View(model);
        }


    }
}