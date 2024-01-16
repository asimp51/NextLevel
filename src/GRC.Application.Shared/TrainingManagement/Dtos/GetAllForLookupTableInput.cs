using Abp.Application.Services.Dto;

namespace GRC.TrainingManagement.Dtos
{
    public class GetAllForLookupTableInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}