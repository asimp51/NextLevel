namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class DepartmentLookupDto
    {
        public long Id { get; set; }
        public string DepartmentName { get; set; }
        public string CompanyName { get; set; }
        public string DisplayText { get; set; } // "DepartmentName (CompanyName)"
    }
}
