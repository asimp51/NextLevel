using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class GetSkillSetRoleForEditOutput
    {
        public CreateOrEditSkillSetRoleDto SkillSetRole { get; set; }

        public string SkillSetTitle { get; set; }

        public string RoleName { get; set; }

        public string LTDesignationDesignationTitle { get; set; }

        public string UserName { get; set; }

    }
}