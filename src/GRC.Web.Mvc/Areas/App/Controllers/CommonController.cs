using System.Collections.Generic;
using System.Linq;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Authorization.Permissions;
using GRC.Authorization.Permissions.Dto;
using GRC.Web.Areas.App.Models.Common.Modals;
using GRC.Web.Controllers;
using GRC.RiskManagement;
using System.Threading.Tasks;
using GRC.RiskManagement.Dtos;
using Abp.Domain.Repositories;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize]
    public class CommonController : GRCControllerBase
    {
        private readonly IPermissionAppService _permissionAppService;
      

        public CommonController(IRepository<LegendKey> legendKeyRepository,IPermissionAppService permissionAppService)
        {
            _permissionAppService = permissionAppService;
          
        }

        public PartialViewResult LookupModal(LookupModalViewModel model)
        {
            return PartialView("Modals/_LookupModal", model);
        }

        public PartialViewResult EntityTypeHistoryModal(EntityHistoryModalViewModel input)
        {
            return PartialView("Modals/_EntityTypeHistoryModal", ObjectMapper.Map<EntityHistoryModalViewModel>(input));
        }

        public PartialViewResult PermissionTreeModal(List<string> grantedPermissionNames = null)
        {
            var permissions = _permissionAppService.GetAllPermissions().Items.ToList();

            var model = new PermissionTreeModalViewModel
            {
                Permissions = ObjectMapper.Map<List<FlatPermissionDto>>(permissions).OrderBy(p => p.DisplayName).ToList(),
                GrantedPermissionNames = grantedPermissionNames
            };

            return PartialView("Modals/_PermissionTreeModal", model);
        }

        public PartialViewResult InactivityControllerNotifyModal()
        {
            return PartialView("Modals/_InactivityControllerNotifyModal");
        }


       
    }
}