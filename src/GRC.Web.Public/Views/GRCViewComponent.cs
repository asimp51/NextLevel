using Abp.AspNetCore.Mvc.ViewComponents;

namespace GRC.Web.Public.Views
{
    public abstract class GRCViewComponent : AbpViewComponent
    {
        protected GRCViewComponent()
        {
            LocalizationSourceName = GRCConsts.LocalizationSourceName;
        }
    }
}