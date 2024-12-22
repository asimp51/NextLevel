using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBCResourceForEditOutput
    {
        public CreateOrEditBCResourceDto BCResource { get; set; }

    }
}