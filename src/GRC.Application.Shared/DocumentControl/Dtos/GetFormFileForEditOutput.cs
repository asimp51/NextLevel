using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class GetFormFileForEditOutput
    {
        public CreateOrEditFormFileDto FormFile { get; set; }

        public string FormEntryFormName { get; set; }

    }
}