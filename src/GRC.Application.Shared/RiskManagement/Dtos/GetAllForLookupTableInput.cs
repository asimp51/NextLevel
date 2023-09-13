using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}