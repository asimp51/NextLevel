using Abp.Application.Services.Dto;

namespace GRC.DocumentManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}