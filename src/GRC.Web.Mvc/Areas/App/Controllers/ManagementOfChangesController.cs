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
using System.Collections.Generic;
using GRC.OrganizationContext;
using Abp.IO.Extensions;
using Abp.UI;
using DinkToPdf;
using GRC.DocumentControl.Dtos;
using GRC.WorkManagement;
using Microsoft.AspNetCore.Http;
using GRC.WorkManagement.Dtos;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementOfChanges)]
    public class ManagementOfChangesController : GRCControllerBase
    {
        private readonly IManagementOfChangesAppService _managementOfChangesAppService;
        private readonly IRiskIdentificationsAppService _riskIdentificationsAppService;
        private readonly IProjectFilesAppService _projectFilesAppService;

        public ManagementOfChangesController(IProjectFilesAppService projectFilesAppService,IRiskIdentificationsAppService riskIdentificationsAppService,IManagementOfChangesAppService managementOfChangesAppService)
        {
            _managementOfChangesAppService = managementOfChangesAppService;
            _riskIdentificationsAppService = riskIdentificationsAppService;
            _projectFilesAppService = projectFilesAppService;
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
                ManagementOfChangeRiskCategoryList = await _managementOfChangesAppService.GetAllRiskCategoryForTableDropdown(),
                ManagementOfChangeOrganizationUnitList = await _managementOfChangesAppService.GetAllOrganizationUnitForTableDropdown(),
                RiskIdentification= id.HasValue ? await _managementOfChangesAppService.GetAllRiskIdentification((int)id) : new List<RiskIdentificationDto>() ,
                ProjectFileUserList = await _managementOfChangesAppService.UserListWithDepartment(),
                SelectedApproversId = await _managementOfChangesAppService.GetSelectedUser(id),
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditManagementOfChangeDto obj, IFormCollection Form)
        {

            var Id = await _managementOfChangesAppService.CreateOrEdit(obj);
            foreach (var itm in obj.RiskIdentification)
            {
                CreateOrEditRiskIdentificationDto Ri = new CreateOrEditRiskIdentificationDto();
                Ri.Id = Id;
                Ri.ManagementOfChangeId = Id;
                Ri.RiskCategoryId = itm.RiskCategoryId;
                Ri.Remarks=itm.Remarks;
                Ri.ControlLimit=itm.ControlLimit;

               await _riskIdentificationsAppService.CreateOrEdit(Ri);
            }

            CreateProjectFileDto Pf = new CreateProjectFileDto();
            Pf.RecordId = (int?)Id;
            Pf.FlowType = obj.FlowType;
            Pf.Resolution = obj.Description;
            Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.MOC;
            Pf.IsApproval = true;
            Pf.Approvers = obj.Approvers;
            await _projectFilesAppService.Create(Pf);

        

            
            return Json(Pf.Id);
        }

        public async Task<PartialViewResult> ViewManagementOfChangeModal(int id)
        {
           
            var    getManagementOfChangeForEditOutput = await _managementOfChangesAppService.GetManagementOfChangeForEdit(new EntityDto { Id = (int)id });
        

            var viewModel = new CreateOrEditManagementOfChangeModalViewModel()
            {
                ManagementOfChange = getManagementOfChangeForEditOutput.ManagementOfChange,
                UserName = getManagementOfChangeForEditOutput.UserName,
                UserName2 = getManagementOfChangeForEditOutput.UserName2,
                TypeOfChangeTitle = getManagementOfChangeForEditOutput.TypeOfChangeTitle,
                OrganizationUnitDisplayName = getManagementOfChangeForEditOutput.OrganizationUnitDisplayName,
                ManagementOfChangeUserList = await _managementOfChangesAppService.GetAllUserForTableDropdown(),
                ManagementOfChangeTypeOfChangeList = await _managementOfChangesAppService.GetAllTypeOfChangeForTableDropdown(),
                ManagementOfChangeRiskCategoryList = await _managementOfChangesAppService.GetAllRiskCategoryForTableDropdown(),
                ManagementOfChangeOrganizationUnitList = await _managementOfChangesAppService.GetAllOrganizationUnitForTableDropdown(),
                RiskIdentification = await _managementOfChangesAppService.GetAllRiskIdentification((int)id),
                ProjectFileUserList = await _managementOfChangesAppService.UserListWithDepartment(),
                SelectedApproversId = await _managementOfChangesAppService.GetSelectedUser(id),
            };

            return PartialView("_ViewManagementOfChangeModal", viewModel);
        }

    }
}