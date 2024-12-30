using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BIProcessDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public int? BIDepartmentId { get; set; }

    }
}