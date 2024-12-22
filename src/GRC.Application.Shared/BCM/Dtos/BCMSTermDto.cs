using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCMSTermDto : EntityDto
    {
        public string Term { get; set; }

        public string Abbreviation { get; set; }

        public string Explanation { get; set; }

    }
}