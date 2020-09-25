using Abp.Domain.Services;

namespace GRC
{
    public abstract class GRCDomainServiceBase : DomainService
    {
        /* Add your common members for all your domain services. */

        protected GRCDomainServiceBase()
        {
            LocalizationSourceName = GRCConsts.LocalizationSourceName;
        }
    }
}
