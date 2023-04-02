using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ManagementOfChanges;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.MOC;
using GRC.MOC.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Web.Areas.App.Models.DocumentManagements;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges)]
    public class ManagementOfChangesController : GRCControllerBase
    {
        private readonly IManagementOfChangesAppService _managementOfChangesAppService;

        public ManagementOfChangesController(IManagementOfChangesAppService managementOfChangesAppService)
        {
            _managementOfChangesAppService = managementOfChangesAppService;

        }

        public ActionResult Index()
        {
            var model = new ManagementOfChangesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public ActionResult Setup()
        {

            var model = new ManagementOfChangesViewModel
            {
                FilterText = ""
            };

            return View(model);
        }


        [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges_Create, AppPermissions.Pages_ManagementOfChanges_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetManagementOfChangeForEditOutput getManagementOfChangeForEditOutput;

            if (id.HasValue)
            {
                getManagementOfChangeForEditOutput = await _managementOfChangesAppService.GetManagementOfChangeForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getManagementOfChangeForEditOutput = new GetManagementOfChangeForEditOutput
                {
                    ManagementOfChange = new CreateOrEditManagementOfChangeDto()
                };
                getManagementOfChangeForEditOutput.ManagementOfChange.ImplementationDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditManagementOfChangeModalViewModel()
            {
                ManagementOfChange = getManagementOfChangeForEditOutput.ManagementOfChange,
                UserName = getManagementOfChangeForEditOutput.UserName,
                UserName2 = getManagementOfChangeForEditOutput.UserName2,
                TypeOfChangeTitle = getManagementOfChangeForEditOutput.TypeOfChangeTitle,
                OrganizationUnitDisplayName = getManagementOfChangeForEditOutput.OrganizationUnitDisplayName,
                ManagementOfChangeUserList = await _managementOfChangesAppService.GetAllUserForTableDropdown(),
                ManagementOfChangeTypeOfChangeList = await _managementOfChangesAppService.GetAllTypeOfChangeForTableDropdown(),
                ManagementOfChangeOrganizationUnitList = await _managementOfChangesAppService.GetAllOrganizationUnitForTableDropdown(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewManagementOfChangeModal(int id)
        {
            var getManagementOfChangeForViewDto = await _managementOfChangesAppService.GetManagementOfChangeForView(id);

            var model = new ManagementOfChangeViewModel()
            {
                ManagementOfChange = getManagementOfChangeForViewDto.ManagementOfChange
                ,
                UserName = getManagementOfChangeForViewDto.UserName

                ,
                UserName2 = getManagementOfChangeForViewDto.UserName2

                ,
                TypeOfChangeTitle = getManagementOfChangeForViewDto.TypeOfChangeTitle

                ,
                OrganizationUnitDisplayName = getManagementOfChangeForViewDto.OrganizationUnitDisplayName

            };

            return PartialView("_ViewManagementOfChangeModal", model);
        }

    }
}