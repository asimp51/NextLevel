using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSMediaTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.DocumentControl;
using GRC.QMS.Master.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSMediaTypes)]
    public class TblQMSMediaTypesController : GRCControllerBase
    {
        private readonly ITblQMSMediaTypesAppService _tblQMSMediaTypesAppService;

        public TblQMSMediaTypesController(ITblQMSMediaTypesAppService tblQMSMediaTypesAppService)
        {
            _tblQMSMediaTypesAppService = tblQMSMediaTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSMediaTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblQMSMediaTypes_Create, AppPermissions.Pages_TblQMSMediaTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblQMSMediaTypeForEditOutput getTblQMSMediaTypeForEditOutput;

				if (id.HasValue){
					getTblQMSMediaTypeForEditOutput = await _tblQMSMediaTypesAppService.GetTblQMSMediaTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSMediaTypeForEditOutput = new GetTblQMSMediaTypeForEditOutput{
						TblQMSMediaType = new CreateOrEditTblQMSMediaTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSMediaTypeViewModel()
				{
					TblQMSMediaType = getTblQMSMediaTypeForEditOutput.TblQMSMediaType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblQMSMediaType(int id)
        {
			var getTblQMSMediaTypeForViewDto = await _tblQMSMediaTypesAppService.GetTblQMSMediaTypeForView(id);

            var model = new TblQMSMediaTypeViewModel()
            {
                TblQMSMediaType = getTblQMSMediaTypeForViewDto.TblQMSMediaType
            };

            return View(model);
        }


    }
}