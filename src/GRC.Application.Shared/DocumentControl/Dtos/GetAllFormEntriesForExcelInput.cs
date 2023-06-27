using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllFormEntriesForExcelInput
    {
        public string Filter { get; set; }

        public string JsonDataFilter { get; set; }

        public string FormBuilderFormNameFilter { get; set; }

    }
}