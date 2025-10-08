namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditPlanFileDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileExtension { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
    }
}
