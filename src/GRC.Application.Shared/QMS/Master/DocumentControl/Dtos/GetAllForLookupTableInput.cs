using Abp.Application.Services.Dto;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}