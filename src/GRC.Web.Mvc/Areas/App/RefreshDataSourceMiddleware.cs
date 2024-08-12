
//using Microsoft.AspNetCore.Http;
//using System.Threading.Tasks;
//using System.Xml.Linq;
//namespace GRC.Web.Areas.App
//{
    

//    public class RefreshDataSourceMiddleware
//    {
//        private readonly RequestDelegate _next;
//        private readonly MultiTenantDashboardConfigurator _configurator;

//        public RefreshDataSourceMiddleware(RequestDelegate next, MultiTenantDashboardConfigurator configurator)
//        {
//            _next = next;
//            _configurator = configurator;
//        }

//        public async Task Invoke(HttpContext context)
//        {
//            // Refresh data source here  
//            XDocument newDocument = XDocument.Parse("<root><element>UpdatedValue</element></root>");
//            _configurator.AddCustomDocument("newDocumentKey", newDocument);

//            await _next(context);
//        }
//    }

//}
