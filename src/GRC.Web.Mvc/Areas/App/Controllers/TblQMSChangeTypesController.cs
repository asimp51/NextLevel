using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSChangeTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.Operations;
using GRC.QMS.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSChangeTypes)]
    public class TblQMSChangeTypesController : GRCControllerBase
    {
        private readonly ITblQMSChangeTypesAppService _tblQMSChangeTypesAppService;

        public TblQMSChangeTypesController(ITblQMSChangeTypesAppService tblQMSChangeTypesAppService)
        {
            _tblQMSChangeTypesAppService = tblQMSChangeTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSChangeTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblQMSChangeTypes_Create, AppPermissions.Pages_TblQMSChangeTypes_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblQMSChangeTypeForEditOutput getTblQMSChangeTypeForEditOutput;

				if (id.HasValue){
					getTblQMSChangeTypeForEditOutput = await _tblQMSChangeTypesAppService.GetTblQMSChangeTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSChangeTypeForEditOutput = new GetTblQMSChangeTypeForEditOutput{
						TblQMSChangeType = new CreateOrEditTblQMSChangeTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSChangeTypeViewModel()
				{
					TblQMSChangeType = getTblQMSChangeTypeForEditOutput.TblQMSChangeType,                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblQMSChangeType(int id)
        {
			var getTblQMSChangeTypeForViewDto = await _tblQMSChangeTypesAppService.GetTblQMSChangeTypeForView(id);

            var model = new TblQMSChangeTypeViewModel()
            {
                TblQMSChangeType = getTblQMSChangeTypeForViewDto.TblQMSChangeType
            };

            return View(model);
        }


    }
}