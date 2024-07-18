using System;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Application.Services.Dto;
using Abp.Organizations;
using GRC.Authorization.Users.Dto;
using GRC.LookUps.Dtos;
using GRC.Organizations.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetRoleDto : EntityDto
    {

        public int SkillSetId { get; set; }

        public int? RoleId { get; set; }

        public int? LTDesignationId { get; set; }

        public int? OrganizationUnitId { get; set; }

        public LTDesignationDto LTDesignationFk { get; set; }

        public UserEditDto UserFk { get; set; }

        public OrganizationUnitDto OrganizationUnitFk { get; set; }

        public virtual int? Target { get; set; }

        public long? UserId { get; set; }

    }
}