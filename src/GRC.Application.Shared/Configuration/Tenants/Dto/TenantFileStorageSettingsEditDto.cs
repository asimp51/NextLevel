using Abp.Auditing;
using GRC.Configuration.Dto;

namespace GRC.Configuration.Tenants.Dto
{
    public class TenantFileStorageSettingsEditDto : FileStorageSettingsEditDto
    {
        public bool UseHostDefaultFileStorageSettings { get; set; }
    }
}