using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBCRecoveryPointObjectiveForEditOutput
    {
        public CreateOrEditBCRecoveryPointObjectiveDto BCRecoveryPointObjective { get; set; }

    }
}