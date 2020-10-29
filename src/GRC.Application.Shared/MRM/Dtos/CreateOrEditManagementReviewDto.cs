
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditManagementReviewDto : EntityDto<int?>
    {

		public int MeetingType { get; set; }
		
		
		public long Department { get; set; }
		
		
		public DateTime MeetingDate { get; set; }
		
		
		public string MeetingLocation { get; set; }
		
		

    }
}