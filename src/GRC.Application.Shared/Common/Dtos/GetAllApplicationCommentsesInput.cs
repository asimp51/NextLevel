using Abp.Application.Services.Dto;
using System;

namespace GRC.Common.Dtos
{
    public class GetAllApplicationCommentsesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string CommentFilter { get; set; }

		public string LatitudeFilter { get; set; }

		public string LongitudeFilter { get; set; }

		public string CoordinatesFilter { get; set; }



    }
}