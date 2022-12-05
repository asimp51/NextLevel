using Abp.Application.Services.Dto;
using System;

namespace GRC.Common.Dtos
{
    public class GetAllApplicationCommentsesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string CommentFilter { get; set; }

		public string LatitudeFilter { get; set; }
		public int ModuleId { get; set; }

		public string LongitudeFilter { get; set; }

		public string CoordinatesFilter { get; set; }
		public int? Id { get; set; }

		public int? MaxReadStateFilter { get; set; }
		public int? MinReadStateFilter { get; set; }

		public int? MaxReceiverReadStateFilter { get; set; }
		public int? MinReceiverReadStateFilter { get; set; }


		 public string UserNameFilter { get; set; }

		 		 public string UserName2Filter { get; set; }

		 
    }
}