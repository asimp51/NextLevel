using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSDisposalMethods;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.DocumentControl;
using GRC.QMS.Master.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSDisposalMethods)]
    public class TblQMSDisposalMethodsController : GRCControllerBase
    {
        private readonly ITblQMSDisposalMethodsAppService _tblQMSDisposalMethodsAppService;

        public TblQMSDisposalMethodsController(ITblQMSDisposalMethodsAppService tblQMSDisposalMethodsAppService)
        {
            _tblQMSDisposalMethodsAppService = tblQMSDisposalMethodsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSDisposalMethodsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblQMSDisposalMethods_Create, AppPermissions.Pages_TblQMSDisposalMethods_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblQMSDisposalMethodForEditOutput getTblQMSDisposalMethodForEditOutput;

				if (id.HasValue){
					getTblQMSDisposalMethodForEditOutput = await _tblQMSDisposalMethodsAppService.GetTblQMSDisposalMethodForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSDisposalMethodForEditOutput = new GetTblQMSDisposalMethodForEditOutput{
						TblQMSDisposalMethod = new CreateOrEditTblQMSDisposalMethodDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSDisposalMethodViewModel()
				{
					TblQMSDisposalMethod = getTblQMSDisposalMethodForEditOutput.TblQMSDisposalMethod,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblQMSDisposalMethod(int id)
        {
			var getTblQMSDisposalMethodForViewDto = await _tblQMSDisposalMethodsAppService.GetTblQMSDisposalMethodForView(id);

            var model = new TblQMSDisposalMethodViewModel()
            {
                TblQMSDisposalMethod = getTblQMSDisposalMethodForViewDto.TblQMSDisposalMethod
            };

            return View(model);
        }


    }
}