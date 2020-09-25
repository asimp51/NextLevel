using Abp.AutoMapper;
using GRC.MultiTenancy.Dto;

namespace GRC.Web.Models.TenantRegistration
{
    [AutoMapFrom(typeof(EditionsSelectOutput))]
    public class EditionsSelectViewModel : EditionsSelectOutput
    {
    }
}
