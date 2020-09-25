
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLTMeetingTypeDto : EntityDto<int?>
    {

		[StringLength(LTMeetingTypeConsts.MaxMeetingTypeNameLength, MinimumLength = LTMeetingTypeConsts.MinMeetingTypeNameLength)]
		public string MeetingTypeName { get; set; }
		
		

    }
}