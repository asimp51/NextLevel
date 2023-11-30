using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditRecordPermissionDto : EntityDto<int?>
    {

        public int? RecordId { get; set; }

        public int? ModuleId { get; set; }
		public string[] Permissions { get; set; }
		public string Users { get; set; }

		public string ViewUsers { get; set; }
		public string EditUsers { get; set; }
		public string DeleteUsers { get; set; }
        public string FillUsers { get; set; }
		public  long PermissionId { get; set; }


	}
}