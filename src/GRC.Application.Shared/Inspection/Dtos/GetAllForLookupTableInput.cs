using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}