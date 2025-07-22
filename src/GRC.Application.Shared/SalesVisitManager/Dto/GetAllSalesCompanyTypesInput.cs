using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dto
{
    public class GetAllSalesCompanyTypesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
        public string NameFilter { get; set; }
        public int? IsActiveFilter { get; set; }
    }
}