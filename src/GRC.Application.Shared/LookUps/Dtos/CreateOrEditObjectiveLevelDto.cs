
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditObjectiveLevelDto : EntityDto<int?>
    {

		public string LevelName { get; set; }

        public int? Type { get; set; }


    }
}