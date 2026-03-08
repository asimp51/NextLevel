using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesCompanySalesAreaLookupTableDto
    {
        public int Id { get; set; }

        public string DisplayName { get; set; }

        public int? CountryId { get; set; }

        public string CountryName { get; set; }
    }
}