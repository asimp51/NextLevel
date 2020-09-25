using Abp.AspNetCore.Mvc.Views;

namespace GRC.Web.Views
{
    public abstract class GRCRazorPage<TModel> : AbpRazorPage<TModel>
    {
        protected GRCRazorPage()
        {
            LocalizationSourceName = GRCConsts.LocalizationSourceName;
        }
    }
}
