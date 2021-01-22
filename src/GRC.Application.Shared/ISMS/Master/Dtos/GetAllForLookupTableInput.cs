using Abp.Application.Services.Dto;

namespace GRC.ISMS.Master.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}