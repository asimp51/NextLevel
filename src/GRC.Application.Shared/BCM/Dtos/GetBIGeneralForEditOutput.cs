using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBIGeneralForEditOutput
    {
        public CreateOrEditBIGeneralDto BIGeneral { get; set; }

        public string UserName { get; set; }

        public string BIProcessTitle { get; set; }

    }
}