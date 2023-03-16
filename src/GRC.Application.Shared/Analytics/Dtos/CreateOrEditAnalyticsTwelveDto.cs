
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GRC.Analytics.Dtos
{
    public class CreateOrEditAnalyticsTwelveDto : EntityDto<int?>
    {

		public string Title { get; set; }
		public IFormFile MyFile { get; set; }


		public string Description { get; set; }
		
		
		public DateTime? StartDate { get; set; }
		
		
		public DateTime EndDate { get; set; }
		
		
		public string Period { get; set; }

        public object JsonData { get; set; }

        public long? UserId { get; set; }
		 
		 		 public long? OrganizationUnitId { get; set; }
		 
		 		 public int? HSESiteId { get; set; }
		 
		 		 public int? AnalyticReportId { get; set; }

        public virtual int? MasterRecordId { get; set; }

        public virtual string ModuleName { get; set; }

        public virtual int? ModuleId { get; set; }
    }
}