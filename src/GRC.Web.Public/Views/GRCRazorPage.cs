using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace GRC.Web.Public.Views
{
    public abstract class GRCRazorPage<TModel> : AbpRazorPage<TModel>
    {
        [RazorInject]
        public IAbpSession AbpSession { get; set; }

        protected GRCRazorPage()
        {
            LocalizationSourceName = GRCConsts.LocalizationSourceName;
        }
    }
}
