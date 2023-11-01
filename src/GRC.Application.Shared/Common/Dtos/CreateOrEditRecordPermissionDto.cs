using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditRecordPermissionDto : EntityDto<int?>
    {

        public int? RecordId { get; set; }

        public int ModuleId { get; set; }

        public bool View { get; set; }

        public bool Edit { get; set; }

        public bool Create { get; set; }

        public bool Delete { get; set; }

        public string NotifiedUsers { get; set; }

        public bool Filled { get; set; }

        public bool Edited { get; set; }

        public long UserId { get; set; }

    }
}