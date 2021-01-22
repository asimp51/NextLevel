using Abp.Application.Services.Dto;

namespace GRC.FSMS.Master.Recal.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}