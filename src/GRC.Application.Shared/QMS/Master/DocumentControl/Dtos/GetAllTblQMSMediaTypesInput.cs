using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class GetAllTblQMSMediaTypesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string MediaTypeNameFilter { get; set; }



    }
}