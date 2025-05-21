using System.Collections.Generic;
using System.Linq;
using Abp.Authorization.Users;
using Abp.AutoMapper;
using GRC.Authorization.Users.Dto;
using GRC.MRM.Dtos;
using GRC.Security;
using GRC.Web.Areas.App.Models.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.Users
{
    [AutoMapFrom(typeof(GetUserForEditOutput))]
    public class CreateOrEditUserModalViewModel : GetUserForEditOutput, IOrganizationUnitsEditViewModel
    {
        public bool CanChangeUserName => User.UserName != AbpUserBase.AdminUserName;
        public List<DesignationLookupTableDto> DesignationList { get; set; }
        public IEnumerable<SelectListItem> DepartmentList { get; set; }

		public IEnumerable<Employee> Manager { get; set; }
        public string[] Managers { get; set; }

        public int AssignedRoleCount
        {
            get { return Roles.Count(r => r.IsAssigned); }
        }
        public List<SelectListItem> SexType { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Male" },
        new SelectListItem { Value = "2", Text = "Female" },




    };

        public bool IsEditMode => User.Id.HasValue;

        public PasswordComplexitySetting PasswordComplexitySetting { get; set; }
    }
}