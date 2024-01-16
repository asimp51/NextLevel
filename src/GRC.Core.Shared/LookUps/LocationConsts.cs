namespace GRC.LookUps
{
    public class LocationConsts
    {

    }

	public interface IMayHaveLocation
	{
		//
		// Summary:
		//     Abp.Organizations.OrganizationUnit's Id which this entity belongs to. Can be
		//     null if this entity is not related to any Abp.Organizations.OrganizationUnit.
		int? LocationId { get; set; }
	}

}