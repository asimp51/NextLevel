using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class GetDocumentActivityForEditOutput
    {
		public CreateOrEditDocumentActivityDto DocumentActivity { get; set; }

		public string DocumentProcessProcessName { get; set;}

		public string LTDesignationDesignationTitle { get; set;}


    }
}