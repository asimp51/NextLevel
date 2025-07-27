using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class ObjectiveObjectiveLevelLookupTableDto
    {
		public int Id { get; set; }

		public string DisplayName { get; set; }
    }

    public class OrganizationUnitDetailsDto
    {
        public string Vision { get; set; }
        public string Mission { get; set; }
        public string Values { get; set; }
        // Other properties...
    }
}