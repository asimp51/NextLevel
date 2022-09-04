using System.Collections.Generic;
using System.Linq;
using Abp.Authorization.Users;
using Abp.AutoMapper;
using GRC.Authorization.Users.Dto;
using GRC.Security;
using GRC.Web.Areas.App.Models.Common;

namespace GRC.Web.Areas.App.Models.Users
{
    [AutoMapFrom(typeof(GetUserForEditOutput))]
    public class CreateOrEditUserModalViewModel : GetUserForEditOutput, IOrganizationUnitsEditViewModel
    {
        public bool CanChangeUserName => User.UserName != AbpUserBase.AdminUserName;
        public List<DesignationLookupTableDto> DesignationList { get; set; }
        public List<DepartmentLookupTableDto> DepartmentList { get; set; }


        public int AssignedRoleCount
        {
            get { return Roles.Count(r => r.IsAssigned); }
        }

        public bool IsEditMode => User.Id.HasValue;

        public PasswordComplexitySetting PasswordComplexitySetting { get; set; }
    }
}