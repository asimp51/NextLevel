using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class GetDocumentFlowLineForEditOutput
    {
		public CreateOrEditDocumentFlowLineDto DocumentFlowLine { get; set; }


    }
}