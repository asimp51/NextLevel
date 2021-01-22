using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class GetAllTblQMSDisposalMethodsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DisposalMethodNameFilter { get; set; }



    }
}