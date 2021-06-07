
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditTblTeamDto : EntityDto<int?>
    {

		public string TeamName { get; set; }
		
		

    }
}