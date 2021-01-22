
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.FSMS.Master.Planning.Dtos
{
    public class CreateOrEditTblFSCompositionUnitDto : EntityDto<int?>
    {

		[Required]
		public string CompositionUnitName { get; set; }
		
		

    }
}