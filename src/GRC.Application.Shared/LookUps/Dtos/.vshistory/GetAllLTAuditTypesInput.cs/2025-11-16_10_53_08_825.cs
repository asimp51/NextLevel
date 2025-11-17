using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllLTAuditTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
        public string AuditTypeNameFilter { get; set; }

        public string DefaultAuditTypeName { get; set; }



    }
}