using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
using Microsoft.AspNetCore.Mvc;
using DevExpress.AspNetCore.Reporting.QueryBuilder;
using DevExpress.AspNetCore.Reporting.QueryBuilder.Native.Services;
using DevExpress.AspNetCore.Reporting.ReportDesigner;
using DevExpress.AspNetCore.Reporting.ReportDesigner.Native.Services;

namespace GRC.Web.Areas.App
{
    [IgnoreAntiforgeryToken]
    public class CustomWebDocumentViewerController : WebDocumentViewerController
    {
        public CustomWebDocumentViewerController(IWebDocumentViewerMvcControllerService controllerService) : base(controllerService) { }
    }

	[IgnoreAntiforgeryToken]
	public class CustomReportDesignerController : ReportDesignerController
	{
		public CustomReportDesignerController(IReportDesignerMvcControllerService controllerService)
			: base(controllerService) { }
	}

	[IgnoreAntiforgeryToken]
	public class CustomQueryBuilderController : QueryBuilderController
	{
		public CustomQueryBuilderController(IQueryBuilderMvcControllerService controllerService)
			: base(controllerService) { }
	}
}
