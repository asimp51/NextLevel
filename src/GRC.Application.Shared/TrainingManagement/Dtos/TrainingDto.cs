using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class TrainingDto : EntityDto
    {
        public string Title { get; set; }
        public string SkillsetTitle { get; set; }
        public string TrainingTitle { get; set; }
		public int? RegisterId { get; set; }
		public int? ParentId { get; set; }


		public string FullName { get; set; }
        public string RoleName { get; set; }
        public string DepartmentName { get; set; }
        public string DesignationTitle { get; set; }

        public int Target { get; set; }
        public int IsRequired { get; set; }

        public string Description { get; set; }
        public virtual string TrainingProvider { get; set; }
        public virtual int? ExpiryNo { get; set; }
        public virtual int? ExpiryFrequency { get; set; }
        public virtual DateTime? Expiry { get; set; }
        public virtual DateTime? Booking { get; set; }
        public virtual string Notes { get; set; }

        public virtual long UserId { get; set; }

        public virtual string Department { get; set; }

        public virtual string Designation { get; set; }
        public virtual string Role { get; set; }
        public List<TrainingRegisterDto> TrainingRegisters { get; set; }


    }
}