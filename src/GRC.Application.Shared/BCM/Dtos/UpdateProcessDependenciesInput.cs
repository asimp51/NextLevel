using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class UpdateProcessDependenciesInput
    {
        [Required]
        public int ProcessId { get; set; }

        public string UpstreamJson { get; set; }

        public string DownstreamJson { get; set; }

        public string ExternalJson { get; set; }

        public string DependenciesJson { get; set; }
    }
}