using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class GetRecordPermissionForEditOutput
    {
        public CreateOrEditRecordPermissionDto RecordPermission { get; set; }

        public string UserName { get; set; }

    }
}