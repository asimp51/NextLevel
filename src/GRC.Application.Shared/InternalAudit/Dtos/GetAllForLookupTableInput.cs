using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}