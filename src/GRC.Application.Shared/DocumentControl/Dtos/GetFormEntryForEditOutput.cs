using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class GetFormEntryForEditOutput
    {
        public CreateOrEditFormEntryDto FormEntry { get; set; }

        public string FormBuilderFormName { get; set; }
        public string FormBuilderFormJson { get; set; }


    }
}