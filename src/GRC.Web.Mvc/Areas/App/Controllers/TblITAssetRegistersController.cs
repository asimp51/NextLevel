using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblITAssetRegisters;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.ISMS.App.Asset;
using GRC.ISMS.App.Asset.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblITAssetRegisters)]
    public class TblITAssetRegistersController : GRCControllerBase
    {
        private readonly ITblITAssetRegistersAppService _tblITAssetRegistersAppService;

        public TblITAssetRegistersController(ITblITAssetRegistersAppService tblITAssetRegistersAppService)
        {
            _tblITAssetRegistersAppService = tblITAssetRegistersAppService;
        }

        public ActionResult Index()
        {
            var model = new TblITAssetRegistersViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblITAssetRegisters_Create, AppPermissions.Pages_TblITAssetRegisters_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblITAssetRegisterForEditOutput getTblITAssetRegisterForEditOutput;

				if (id.HasValue){
					getTblITAssetRegisterForEditOutput = await _tblITAssetRegistersAppService.GetTblITAssetRegisterForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblITAssetRegisterForEditOutput = new GetTblITAssetRegisterForEditOutput{
						TblITAssetRegister = new CreateOrEditTblITAssetRegisterDto()
					};
				}

				var viewModel = new CreateOrEditTblITAssetRegisterViewModel()
				{
					TblITAssetRegister = getTblITAssetRegisterForEditOutput.TblITAssetRegister,
					TblITAssetCategoryAssetCategory = getTblITAssetRegisterForEditOutput.TblITAssetCategoryAssetCategory,
					TblITAssetSubCategoryAssetSubCategoryName = getTblITAssetRegisterForEditOutput.TblITAssetSubCategoryAssetSubCategoryName,
					UserName = getTblITAssetRegisterForEditOutput.UserName,
					TblITAssetRegisterTblITAssetCategoryList = await _tblITAssetRegistersAppService.GetAllTblITAssetCategoryForTableDropdown(),
					TblITAssetRegisterTblITAssetSubCategoryList = await _tblITAssetRegistersAppService.GetAllTblITAssetSubCategoryForTableDropdown(),
					TblITAssetRegisterUserList = await _tblITAssetRegistersAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblITAssetRegister(int id)
        {
			var getTblITAssetRegisterForViewDto = await _tblITAssetRegistersAppService.GetTblITAssetRegisterForView(id);

            var model = new TblITAssetRegisterViewModel()
            {
                TblITAssetRegister = getTblITAssetRegisterForViewDto.TblITAssetRegister
                , TblITAssetCategoryAssetCategory = getTblITAssetRegisterForViewDto.TblITAssetCategoryAssetCategory 

                , TblITAssetSubCategoryAssetSubCategoryName = getTblITAssetRegisterForViewDto.TblITAssetSubCategoryAssetSubCategoryName 

                , UserName = getTblITAssetRegisterForViewDto.UserName 

            };

            return View(model);
        }


    }
}