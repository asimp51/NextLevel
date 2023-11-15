using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.RecordPermissions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Common;
using GRC.Common.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Data;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class RecordPermissionsController : GRCControllerBase
    {
        private readonly IRecordPermissionsAppService _recordPermissionsAppService;

        public RecordPermissionsController(IRecordPermissionsAppService recordPermissionsAppService)
        {
            _recordPermissionsAppService = recordPermissionsAppService;

        }

        public ActionResult Index()
        {
            var model = new RecordPermissionsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id,int? RecordId,int? ModuleId)
        {
            GetRecordPermissionForEditOutput getRecordPermissionForEditOutput;
           
            if (id.HasValue)
            {
                getRecordPermissionForEditOutput = await _recordPermissionsAppService.GetRecordPermissionForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getRecordPermissionForEditOutput = new GetRecordPermissionForEditOutput
                {
                    RecordPermission = new CreateOrEditRecordPermissionDto
                    {
                        RecordId= RecordId,
                        ModuleId= ModuleId
					}
                };
            }

            var viewModel = new CreateOrEditRecordPermissionModalViewModel()
            {
                RecordPermission = getRecordPermissionForEditOutput.RecordPermission,
                UserName = getRecordPermissionForEditOutput.UserName,
                RecordPermissionUserList = await _recordPermissionsAppService.UserListWithDepartment(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewRecordPermissionModal(int id)
        {
            var getRecordPermissionForViewDto = await _recordPermissionsAppService.GetRecordPermissionForView(id);

            var model = new RecordPermissionViewModel()
            {
                RecordPermission = getRecordPermissionForViewDto.RecordPermission
                ,
                UserName = getRecordPermissionForViewDto.UserName

            };

            return PartialView("_ViewRecordPermissionModal", model);
        }

    }
}