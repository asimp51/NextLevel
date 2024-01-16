using GRC.TrainingManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SkillSetRoles
{
    public class CreateOrEditSkillSetRoleModalViewModel
    {
        public CreateOrEditSkillSetRoleDto SkillSetRole { get; set; }

        public string SkillSetTitle { get; set; }

        public string RoleName { get; set; }

        public string LTDesignationDesignationTitle { get; set; }

        public string UserName { get; set; }

        public List<SkillSetRoleSkillSetLookupTableDto> SkillSetRoleSkillSetList { get; set; }

        public List<SkillSetRoleRoleLookupTableDto> SkillSetRoleRoleList { get; set; }

        public List<SkillSetRoleLTDesignationLookupTableDto> SkillSetRoleLTDesignationList { get; set; }

        public List<SkillSetRoleUserLookupTableDto> SkillSetRoleUserList { get; set; }

        public bool IsEditMode => SkillSetRole.Id.HasValue;
    }
}