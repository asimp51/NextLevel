using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class FormBuilderDto : EntityDto
    {
        public string FormName { get; set; }

        public virtual string AutoCode { get; set; }
        public virtual int? Type { get; set; }
        public virtual bool Favorite { get; set; }
        public string FormDescription { get; set; }

        public string JsonData { get; set; }

        public int? IsApproved { get; set; }
        public int? Count { get; set; }

        public List<FormEntryDto> FormEntryList { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}