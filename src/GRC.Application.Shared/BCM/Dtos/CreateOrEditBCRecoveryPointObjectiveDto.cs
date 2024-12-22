using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCRecoveryPointObjectiveDto : EntityDto<int?>
    {

        public string Title { get; set; }

        public string Description { get; set; }

        public int? RPONumber { get; set; }

        public int? RPOSign { get; set; }

        public int? RPORange { get; set; }

    }
}