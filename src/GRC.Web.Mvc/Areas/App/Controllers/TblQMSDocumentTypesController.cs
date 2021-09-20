using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblQMSDocumentTypes;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.QMS.Master.DocumentControl;
using GRC.QMS.Master.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblQMSDocumentTypes)]
    public class TblQMSDocumentTypesController : GRCControllerBase
    {
        private readonly ITblQMSDocumentTypesAppService _tblQMSDocumentTypesAppService;

        public TblQMSDocumentTypesController(ITblQMSDocumentTypesAppService tblQMSDocumentTypesAppService)
        {
            _tblQMSDocumentTypesAppService = tblQMSDocumentTypesAppService;
        }

        public ActionResult Index()
        {
            var model = new TblQMSDocumentTypesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TblQMSDocumentTypes_Create, AppPermissions.Pages_TblQMSDocumentTypes_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTblQMSDocumentTypeForEditOutput getTblQMSDocumentTypeForEditOutput;

				if (id.HasValue){
					getTblQMSDocumentTypeForEditOutput = await _tblQMSDocumentTypesAppService.GetTblQMSDocumentTypeForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblQMSDocumentTypeForEditOutput = new GetTblQMSDocumentTypeForEditOutput{
						TblQMSDocumentType = new CreateOrEditTblQMSDocumentTypeDto()
					};
				}

				var viewModel = new CreateOrEditTblQMSDocumentTypeModalViewModel()
				{
					TblQMSDocumentType = getTblQMSDocumentTypeForEditOutput.TblQMSDocumentType,                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTblQMSDocumentTypeModal(int id)
        {
			var getTblQMSDocumentTypeForViewDto = await _tblQMSDocumentTypesAppService.GetTblQMSDocumentTypeForView(id);

            var model = new TblQMSDocumentTypeViewModel()
            {
                TblQMSDocumentType = getTblQMSDocumentTypeForViewDto.TblQMSDocumentType
            };

            return PartialView("_ViewTblQMSDocumentTypeModal", model);
        }


    }
}