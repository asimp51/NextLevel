using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCRecoveryPointObjectiveDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public int? RPONumber { get; set; }

        public int? RPOSign { get; set; }

        public int? RPORange { get; set; }

    }
}