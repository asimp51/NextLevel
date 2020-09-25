using Abp.AutoMapper;
using GRC.Authorization.Roles.Dto;
using GRC.Web.Areas.App.Models.Common;

namespace GRC.Web.Areas.App.Models.Roles
{
    [AutoMapFrom(typeof(GetRoleForEditOutput))]
    public class CreateOrEditRoleModalViewModel : GetRoleForEditOutput, IPermissionsEditViewModel
    {
        public bool IsEditMode => Role.Id.HasValue;
    }
}