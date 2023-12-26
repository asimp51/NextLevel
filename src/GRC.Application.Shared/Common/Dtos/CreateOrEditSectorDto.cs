using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditSectorDto : EntityDto<int?>
    {

        public string Title { get; set; }

        public string Description { get; set; }

    }
}