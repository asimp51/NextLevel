using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class GetInternalAuditScheduleForEditOutput
    {
		public CreateOrEditInternalAuditScheduleDto InternalAuditSchedule { get; set; }


    }
}