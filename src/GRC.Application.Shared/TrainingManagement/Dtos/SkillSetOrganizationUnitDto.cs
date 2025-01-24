using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetOrganizationUnitDto:EntityDto
    {
        public virtual long? OrganizationUnit { get; set; }
        public virtual string DisplayName { get; set; }

    }
}
