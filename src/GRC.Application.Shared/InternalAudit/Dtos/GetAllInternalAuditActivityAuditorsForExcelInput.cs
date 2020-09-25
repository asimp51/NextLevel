using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllInternalAuditActivityAuditorsForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxInternalAuditActivityIdFilter { get; set; }
		public int? MinInternalAuditActivityIdFilter { get; set; }

		public long? MaxAuditorIdFilter { get; set; }
		public long? MinAuditorIdFilter { get; set; }



    }
}