using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class InpectionTypeDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

    }
}