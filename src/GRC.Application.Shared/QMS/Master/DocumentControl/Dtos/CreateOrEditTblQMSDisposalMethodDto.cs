
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class CreateOrEditTblQMSDisposalMethodDto : EntityDto<int?>
    {

		public string DisposalMethodName { get; set; }
		
		

    }
}