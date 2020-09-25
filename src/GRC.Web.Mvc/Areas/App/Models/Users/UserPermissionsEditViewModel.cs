using Abp.AutoMapper;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Areas.App.Models.Common;

namespace GRC.Web.Areas.App.Models.Users
{
    [AutoMapFrom(typeof(GetUserPermissionsForEditOutput))]
    public class UserPermissionsEditViewModel : GetUserPermissionsForEditOutput, IPermissionsEditViewModel
    {
        public User User { get; set; }
    }
}