using System;
using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class TrainingDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }
        public virtual string TrainingProvider { get; set; }
        public virtual int ExpiryNo { get; set; }
        public virtual int ExpiryFrequency { get; set; }
        public virtual int RoleCount { get; set; }
        public virtual int PersonnelCount { get; set; }


    }
}