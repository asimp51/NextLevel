using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditFormEntryDto : AuditedEntityDto<int?>
    {
		public  string FormName { get; set; }
		public  int? IsApproved { get; set; }
		public string JsonData { get; set; }
		public bool IsFineUploader{ get; set; }

		public int FormBuilderId { get; set; }

    }

    public class CreateOrEditFormEntryDto1 : EntityDto<int?>
    {
        public string FormName { get; set; }
        public int? IsApproved { get; set; }
        public string JsonData { get; set; }
        public bool IsFineUploader { get; set; }

        public int FormBuilderId { get; set; }

    }

}