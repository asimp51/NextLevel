using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLocationDto : EntityDto<int?>
    {

        public string Title { get; set; }

        public string Description { get; set; }

        public string Address { get; set; }

    }
}