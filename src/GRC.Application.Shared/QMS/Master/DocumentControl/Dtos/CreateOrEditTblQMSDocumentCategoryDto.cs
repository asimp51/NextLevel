
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class CreateOrEditTblQMSDocumentCategoryDto : EntityDto<int?>
    {

		public string DocumentCategoryName { get; set; }
		
		

    }
}