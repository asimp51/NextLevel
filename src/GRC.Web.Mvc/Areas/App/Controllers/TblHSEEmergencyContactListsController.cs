using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblHSEEmergencyContactLists;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.HSE.Master.Operations;
using GRC.HSE.Master.Operations.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists)]
    public class TblHSEEmergencyContactListsController : GRCControllerBase
    {
        private readonly ITblHSEEmergencyContactListsAppService _tblHSEEmergencyContactListsAppService;

        public TblHSEEmergencyContactListsController(ITblHSEEmergencyContactListsAppService tblHSEEmergencyContactListsAppService)
        {
            _tblHSEEmergencyContactListsAppService = tblHSEEmergencyContactListsAppService;
        }

        public ActionResult Index()
        {
            var model = new TblHSEEmergencyContactListsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists_Create, AppPermissions.Pages_TblHSEEmergencyContactLists_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetTblHSEEmergencyContactListForEditOutput getTblHSEEmergencyContactListForEditOutput;

				if (id.HasValue){
					getTblHSEEmergencyContactListForEditOutput = await _tblHSEEmergencyContactListsAppService.GetTblHSEEmergencyContactListForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblHSEEmergencyContactListForEditOutput = new GetTblHSEEmergencyContactListForEditOutput{
						TblHSEEmergencyContactList = new CreateOrEditTblHSEEmergencyContactListDto()
					};
				}

				var viewModel = new CreateOrEditTblHSEEmergencyContactListViewModel()
				{
					TblHSEEmergencyContactList = getTblHSEEmergencyContactListForEditOutput.TblHSEEmergencyContactList,
					TblHSEEmergencyTypeEmergencyTypeName = getTblHSEEmergencyContactListForEditOutput.TblHSEEmergencyTypeEmergencyTypeName,
					TblHSEEmergencyContactCategoryEmergencyContactCategoryName = getTblHSEEmergencyContactListForEditOutput.TblHSEEmergencyContactCategoryEmergencyContactCategoryName,
					TblHSEEmergencyContactListTblHSEEmergencyTypeList = await _tblHSEEmergencyContactListsAppService.GetAllTblHSEEmergencyTypeForTableDropdown(),
					TblHSEEmergencyContactListTblHSEEmergencyContactCategoryList = await _tblHSEEmergencyContactListsAppService.GetAllTblHSEEmergencyContactCategoryForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewTblHSEEmergencyContactList(int id)
        {
			var getTblHSEEmergencyContactListForViewDto = await _tblHSEEmergencyContactListsAppService.GetTblHSEEmergencyContactListForView(id);

            var model = new TblHSEEmergencyContactListViewModel()
            {
                TblHSEEmergencyContactList = getTblHSEEmergencyContactListForViewDto.TblHSEEmergencyContactList
                , TblHSEEmergencyTypeEmergencyTypeName = getTblHSEEmergencyContactListForViewDto.TblHSEEmergencyTypeEmergencyTypeName 

                , TblHSEEmergencyContactCategoryEmergencyContactCategoryName = getTblHSEEmergencyContactListForViewDto.TblHSEEmergencyContactCategoryEmergencyContactCategoryName 

            };

            return View(model);
        }


    }
}