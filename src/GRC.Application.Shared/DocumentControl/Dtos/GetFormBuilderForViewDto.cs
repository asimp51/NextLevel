namespace GRC.DocumentControl.Dtos
{
    public class GetFormBuilderForViewDto
    {
        public FormBuilderDto FormBuilder { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        public string RecordGroupName { get; set; }

    }
}