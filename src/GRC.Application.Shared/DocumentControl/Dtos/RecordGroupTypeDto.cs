using System;
using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class RecordGroupTypeDto : EntityDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

    }
}