using Abp.Application.Services.Dto;

namespace GRC.MOC.Dtos
{
    public class ManagementOfChangeTypeOfChangeLookupTableDto
    {
        public int Id { get; set; }
        public long? OrganizationUnitId { get; set; }

        public string DisplayName { get; set; }
        public string OrganizationUnitDisplayName { get; set; }

    }
}