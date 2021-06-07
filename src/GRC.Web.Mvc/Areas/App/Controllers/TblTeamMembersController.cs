using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblTeamMembers;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Lookups;
using GRC.Lookups.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_TblTeamMembers)]
    public class TblTeamMembersController : GRCControllerBase
    {
        private readonly ITblTeamMembersAppService _tblTeamMembersAppService;

        public TblTeamMembersController(ITblTeamMembersAppService tblTeamMembersAppService)
        {
            _tblTeamMembersAppService = tblTeamMembersAppService;
        }

        public ActionResult Index()
        {
            var model = new TblTeamMembersViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			 [AbpMvcAuthorize(AppPermissions.Pages_TblTeamMembers_Create, AppPermissions.Pages_TblTeamMembers_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTblTeamMemberForEditOutput getTblTeamMemberForEditOutput;

				if (id.HasValue){
					getTblTeamMemberForEditOutput = await _tblTeamMembersAppService.GetTblTeamMemberForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getTblTeamMemberForEditOutput = new GetTblTeamMemberForEditOutput{
						TblTeamMember = new CreateOrEditTblTeamMemberDto()
					};
				}

				var viewModel = new CreateOrEditTblTeamMemberModalViewModel()
				{
					TblTeamMember = getTblTeamMemberForEditOutput.TblTeamMember,
					TblTeamTeamName = getTblTeamMemberForEditOutput.TblTeamTeamName,
					TblTeamMemberTblTeamList = await _tblTeamMembersAppService.GetAllTblTeamForTableDropdown(),                
				};

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTblTeamMemberModal(int id)
        {
			var getTblTeamMemberForViewDto = await _tblTeamMembersAppService.GetTblTeamMemberForView(id);

            var model = new TblTeamMemberViewModel()
            {
                TblTeamMember = getTblTeamMemberForViewDto.TblTeamMember
                , TblTeamTeamName = getTblTeamMemberForViewDto.TblTeamTeamName 

            };

            return PartialView("_ViewTblTeamMemberModal", model);
        }


    }
}