using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Layout;
using GRC.Web.Session;
using GRC.Web.Views;

namespace GRC.Web.Areas.App.Views.Shared.Components.AppTheme10Footer
{
    public class AppTheme10FooterViewComponent : GRCViewComponent
    {
        private readonly IPerRequestSessionCache _sessionCache;

        public AppTheme10FooterViewComponent(IPerRequestSessionCache sessionCache)
        {
            _sessionCache = sessionCache;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var footerModel = new FooterViewModel
            {
                LoginInformations = await _sessionCache.GetCurrentLoginInformationsAsync()
            };

            return View(footerModel);
        }
    }
}
