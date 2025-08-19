using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}