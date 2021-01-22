
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.FSMS.Master.PRP.Monitoring.Dtos
{
    public class CreateOrEditTblPreRequisiteProgramDto : EntityDto<int?>
    {

		public string NameofthePreRequisiteprogram { get; set; }
		
		

    }
}