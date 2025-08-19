using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesTeamMembers;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesTeamMembers)]
    public class SalesTeamMembersController : GRCControllerBase
    {
        private readonly ISalesTeamMembersAppService _salesTeamMembersAppService;

        public SalesTeamMembersController(ISalesTeamMembersAppService salesTeamMembersAppService)
        {
            _salesTeamMembersAppService = salesTeamMembersAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesTeamMembersViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesTeamMembers_Create, AppPermissions.Pages_SalesTeamMembers_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesTeamMemberForEditOutput getSalesTeamMemberForEditOutput;

            if (id.HasValue)
            {
                getSalesTeamMemberForEditOutput = await _salesTeamMembersAppService.GetSalesTeamMemberForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesTeamMemberForEditOutput = new GetSalesTeamMemberForEditOutput
                {
                    SalesTeamMember = new CreateOrEditSalesTeamMemberDto()
                };
            }

            var viewModel = new CreateOrEditSalesTeamMemberModalViewModel()
            {
                SalesTeamMember = getSalesTeamMemberForEditOutput.SalesTeamMember,
                UserName = getSalesTeamMemberForEditOutput.UserName,
                SalesTeamName = getSalesTeamMemberForEditOutput.SalesTeamName,
                SalesTeamMemberUserList = await _salesTeamMembersAppService.GetAllUserForTableDropdown(),
                SalesTeamMemberSalesTeamList = await _salesTeamMembersAppService.GetAllSalesTeamForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}