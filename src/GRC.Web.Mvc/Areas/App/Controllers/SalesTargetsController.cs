using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesTargets;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesTargets)]
    public class SalesTargetsController : GRCControllerBase
    {
        private readonly ISalesTargetsAppService _salesTargetsAppService;

        public SalesTargetsController(ISalesTargetsAppService salesTargetsAppService)
        {
            _salesTargetsAppService = salesTargetsAppService;

        }

        public ActionResult Index()
        {
            var model = new SalesTargetsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesTargets_Create, AppPermissions.Pages_SalesTargets_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesTargetForEditOutput getSalesTargetForEditOutput;

            if (id.HasValue)
            {
                getSalesTargetForEditOutput = await _salesTargetsAppService.GetSalesTargetForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesTargetForEditOutput = new GetSalesTargetForEditOutput
                {
                    SalesTarget = new CreateOrEditSalesTargetDto()
                };
                getSalesTargetForEditOutput.SalesTarget.To = DateTime.Now;
                getSalesTargetForEditOutput.SalesTarget.From = DateTime.Now;
                getSalesTargetForEditOutput.SalesTarget.Period = DateTime.Now;
            }

            var viewModel = new CreateOrEditSalesTargetModalViewModel()
            {
                SalesTarget = getSalesTargetForEditOutput.SalesTarget,
                UserName = getSalesTargetForEditOutput.UserName,
                SalesTeamName = getSalesTargetForEditOutput.SalesTeamName,
                SalesTargetUserList = await _salesTargetsAppService.GetAllUserForTableDropdown(),
                SalesTargetSalesTeamList = await _salesTargetsAppService.GetAllSalesTeamForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}