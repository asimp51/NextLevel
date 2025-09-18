namespace GRC.BCM.Dtos
{
    public class ProcessWithRTODto
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public string RTO { get; set; }
        public string UpstreamDependenciesJson { get; set; }
        public string DownstreamDependenciesJson { get; set; }
        public string ExternalDependenciesJson { get; set; }
    }
}