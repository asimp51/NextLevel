using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Authorization.Permissions.Dto;
using GRC.Web.Areas.App.Models.Common;

namespace GRC.Web.Areas.App.Models.Roles
{
    public class RoleListViewModel : IPermissionsEditViewModel
    {
        public List<FlatPermissionDto> Permissions { get; set; }

        public List<string> GrantedPermissionNames { get; set; }
    }
}