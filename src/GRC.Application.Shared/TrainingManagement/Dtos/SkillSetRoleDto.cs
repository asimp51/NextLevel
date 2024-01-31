using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetRoleDto : EntityDto
    {

        public int SkillSetId { get; set; }

        public int? RoleId { get; set; }

        public int? LTDesignationId { get; set; }

        public int? OrganizationUnitId { get; set; }
      


        public long? UserId { get; set; }

    }
}