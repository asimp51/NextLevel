using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class GetBCResourceForEditOutput
    {
        public CreateOrEditBCResourceDto BCResource { get; set; }
        public List<CreateOrEditBCResourceDto> BCResources { get; set; }

    }
}