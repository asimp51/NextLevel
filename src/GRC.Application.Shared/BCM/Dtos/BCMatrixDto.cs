using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCMatrixDto : EntityDto
    {
        public string Title { get; set; }

        public string JsonData { get; set; }

    }
}