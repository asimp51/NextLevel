
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class CreateOrEditTblQMSDocumentTypeDto : EntityDto<int?>
    {

		public string DocumentTypeName { get; set; }
		
		

    }
}