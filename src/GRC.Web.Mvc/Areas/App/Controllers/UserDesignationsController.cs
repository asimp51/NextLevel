using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.UserDesignations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_UserDesignations)]
    public class UserDesignationsController : GRCControllerBase
    {
        private readonly IUserDesignationsAppService _userDesignationsAppService;

        public UserDesignationsController(IUserDesignationsAppService userDesignationsAppService)
        {
            _userDesignationsAppService = userDesignationsAppService;
        }

        public ActionResult Index()
        {
            var model = new UserDesignationsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_UserDesignations_Create, AppPermissions.Pages_UserDesignations_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetUserDesignationForEditOutput getUserDesignationForEditOutput;

				if (id.HasValue){
					getUserDesignationForEditOutput = await _userDesignationsAppService.GetUserDesignationForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getUserDesignationForEditOutput = new GetUserDesignationForEditOutput{
						UserDesignation = new CreateOrEditUserDesignationDto()
					};
				}

				var viewModel = new CreateOrEditUserDesignationViewModel()
				{
					UserDesignation = getUserDesignationForEditOutput.UserDesignation,
					LTDesignationDesignationTitle = getUserDesignationForEditOutput.LTDesignationDesignationTitle,
					UserName = getUserDesignationForEditOutput.UserName,
					UserDesignationLTDesignationList = await _userDesignationsAppService.GetAllLTDesignationForTableDropdown(),
					UserDesignationUserList = await _userDesignationsAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewUserDesignation(int id)
        {
			var getUserDesignationForViewDto = await _userDesignationsAppService.GetUserDesignationForView(id);

            var model = new UserDesignationViewModel()
            {
                UserDesignation = getUserDesignationForViewDto.UserDesignation
                , LTDesignationDesignationTitle = getUserDesignationForViewDto.LTDesignationDesignationTitle 

                , UserName = getUserDesignationForViewDto.UserName 

            };

            return View(model);
        }


    }
}