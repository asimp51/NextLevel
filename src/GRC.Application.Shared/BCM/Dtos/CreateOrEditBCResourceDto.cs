using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCResourceDto : EntityDto<int?>
    {

        [Required]
        public string ResourceCategory { get; set; }

        public string Description { get; set; }

        public string Subcategory { get; set; }

        public string Icon { get; set; }

        public string Color { get; set; }

        public string[] BCSubResources { get; set; }


    }
}