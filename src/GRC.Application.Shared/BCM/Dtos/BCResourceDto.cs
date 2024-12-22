using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCResourceDto : EntityDto
    {
        public string ResourceCategory { get; set; }

        public string Description { get; set; }

        public string Subcategory { get; set; }

        public string Icon { get; set; }

        public string Color { get; set; }

    }
}