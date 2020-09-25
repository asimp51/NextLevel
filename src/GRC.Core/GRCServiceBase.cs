using Abp;

namespace GRC
{
    /// <summary>
    /// This class can be used as a base class for services in this application.
    /// It has some useful objects property-injected and has some basic methods most of services may need to.
    /// It's suitable for non domain nor application service classes.
    /// For domain services inherit <see cref="GRCDomainServiceBase"/>.
    /// For application services inherit GRCAppServiceBase.
    /// </summary>
    public abstract class GRCServiceBase : AbpServiceBase
    {
        protected GRCServiceBase()
        {
            LocalizationSourceName = GRCConsts.LocalizationSourceName;
        }
    }
}