
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmergencyProbableConsequenceDto : EntityDto<int?>
    {

		[Required]
		[StringLength(TblHSEEmergencyProbableConsequenceConsts.MaxEmergencyProbableConsequenceNameLength, MinimumLength = TblHSEEmergencyProbableConsequenceConsts.MinEmergencyProbableConsequenceNameLength)]
		public string EmergencyProbableConsequenceName { get; set; }
		
		
		public bool IsActive { get; set; }
		
		

    }
}