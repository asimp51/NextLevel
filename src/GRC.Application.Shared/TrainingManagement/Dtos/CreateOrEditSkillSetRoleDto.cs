using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class CreateOrEditSkillSetRoleDto : EntityDto<int?>
    {

        public int SkillSetId { get; set; }

        public int? RoleId { get; set; }

        public int? LTDesignationId { get; set; }

        public long? UserId { get; set; }

    }
}