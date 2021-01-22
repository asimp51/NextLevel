using Abp.Application.Services.Dto;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
    }
}