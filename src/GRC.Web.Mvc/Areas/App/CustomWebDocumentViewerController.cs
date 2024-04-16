using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
using Microsoft.AspNetCore.Mvc;
using DevExpress.AspNetCore.Reporting.QueryBuilder;
using DevExpress.AspNetCore.Reporting.QueryBuilder.Native.Services;
using DevExpress.AspNetCore.Reporting.ReportDesigner;
using DevExpress.AspNetCore.Reporting.ReportDesigner.Native.Services;
using DevExpress.XtraReports.UI;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
using GRC.EntityFrameworkCore;
using DevExpress.DashboardAspNetCore;
using DevExpress.DashboardWeb;
using Microsoft.AspNetCore.DataProtection;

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

    [IgnoreAntiforgeryToken]
    public class DefaultDashboardController : DashboardController
    {
        public DefaultDashboardController(DashboardConfigurator configurator, IDataProtectionProvider dataProtectionProvider = null)
            : base(configurator, dataProtectionProvider)
        {

        }

    }



    //[IgnoreAntiforgeryToken]
    //public class CustomReportStorageWebExtension :
    //    DevExpress.XtraReports.Web.Extensions.ReportStorageWebExtension
    //{
    //    protected ReportDbContext DbContext { get; set; }
    //    public CustomReportStorageWebExtension(ReportDbContext dbContext)
    //    {
    //        this.DbContext = dbContext;
    //    }

    //    public override bool CanSetData(string url)
    //    {
    //        // Determines whether a report with the specified URL can be saved.
    //        // Add custom logic that returns **false** for reports that should be read-only.
    //        // Return **true** if no valdation is required.
    //        // This method is called only for valid URLs (if the **IsValidUrl** method returns **true**).

    //        return true;
    //    }

    //    public override bool IsValidUrl(string url)
    //    {
    //        // Determines whether the URL passed to the current report storage is valid.
    //        // Implement your own logic to prohibit URLs that contain spaces or other specific characters.
    //        // Return **true** if no validation is required.

    //        return true;
    //    }

    //    public override byte[] GetData(string url)
    //    {
    //        // Uses a specified URL to return report layout data stored within a report storage medium.
    //        // This method is called if the **IsValidUrl** method returns **true**.
    //        // You can use the **GetData** method to process report parameters sent from the client
    //        // if the parameters are included in the report URL's query string.
    //        var reportData = GRCDbContext.Reports.FirstOrDefault(x => x.Name == url);
    //        if (reportData != null)
    //            return reportData.LayoutData;

    //        if (ReportsFactory.Reports.ContainsKey(url))
    //        {
    //            using var ms = new MemoryStream();
    //            using XtraReport report = ReportsFactory.Reports[url]();
    //            report.SaveLayoutToXml(ms);
    //            return ms.ToArray();
    //        }
    //        throw new DevExpress.XtraReports.Web.ClientControls.FaultException(
    //            string.Format("Could not find report '{0}'.", url));
    //    }

    //    public override Dictionary<string, string> GetUrls()
    //    {
    //        // Returns a dictionary that contains the report names (URLs) and display names. 
    //        // The Report Designer uses this method to populate the Open Report and Save Report dialogs.

    //        return DbContext.Reports
    //            .ToList()
    //            .Select(x => x.Name)
    //            .Union(ReportsFactory.Reports.Select(x => x.Key))
    //            .ToDictionary<string, string>(x => x);
    //    }

    //    public override void SetData(XtraReport report, string url)
    //    {
    //        // Saves the specified report to the report storage with the specified name
    //        // (saves existing reports only). 
    //        using var stream = new MemoryStream(); report.SaveLayoutToXml(stream);
    //        var reportData = DbContext.Reports.FirstOrDefault(x => x.Name == url);
    //        if (reportData == null)
    //        {
    //            DbContext.Reports.Add(new ReportItem { Name = url, LayoutData = stream.ToArray() });
    //        }
    //        else
    //        {
    //            reportData.LayoutData = stream.ToArray();
    //        }
    //        DbContext.SaveChanges();
    //    }

    //    public override string SetNewData(XtraReport report, string defaultUrl)
    //    {
    //        // Allows you to validate and correct the specified name (URL).
    //        // This method also allows you to return the resulting name (URL),
    //        // and to save your report to a storage. The method is called only for new reports.
    //        SetData(report, defaultUrl);
    //        return defaultUrl;
    //    }
    //}
}


//namespace AspNetCoreSample.Data
//{
//    public class SqlDataConnectionDescription : DataConnection { }
//    public class JsonDataConnectionDescription : DataConnection { }
//    public abstract class DataConnection
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public string DisplayName { get; set; }
//        public string ConnectionString { get; set; }
//    }

//    public class ReportItem
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public string DisplayName { get; set; }
//        public byte[] LayoutData { get; set; }
//    }

//    public class ReportDbContext : GRCDbContext
//    {
//        public DbSet<JsonDataConnectionDescription> JsonDataConnections { get; set; }
//        public DbSet<SqlDataConnectionDescription> SqlDataConnections { get; set; }
//        public DbSet<ReportItem> Reports { get; set; }
//        public ReportDbContext(DbContextOptions<ReportDbContext> options) : base(options)
//        {
//        }
//        public void InitializeDatabase()
//        {
//            Database.EnsureCreated();

//            var nwindJsonDataConnectionName = "NWindProductsJson";
//            if (!JsonDataConnections.Any(x => x.Name == nwindJsonDataConnectionName))
//            {
//                var newData = new JsonDataConnectionDescription
//                {
//                    Name = nwindJsonDataConnectionName,
//                    DisplayName = "Northwind Products (JSON)",
//                    ConnectionString = "Uri=Data/nwind.json"
//                };
//                JsonDataConnections.Add(newData);
//            }


//            var nwindSqlDataConnectionName = "NWindConnectionString";
//            if (!SqlDataConnections.Any(x => x.Name == nwindSqlDataConnectionName))
//            {
//                var newData = new SqlDataConnectionDescription
//                {
//                    Name = nwindSqlDataConnectionName,
//                    DisplayName = "Northwind Data Connection",
//                    ConnectionString = "XpoProvider=SQLite;Data Source=|DataDirectory|/Data/nwind.db"
//                };
//                SqlDataConnections.Add(newData);
//            }

//            var reportsDataConnectionName = "ReportsDataSqlite";
//            if (!SqlDataConnections.Any(x => x.Name == reportsDataConnectionName))
//            {
//                var newData = new SqlDataConnectionDescription
//                {
//                    Name = reportsDataConnectionName,
//                    DisplayName = "Reports Data (Demo)",
//                    ConnectionString = "XpoProvider=SQLite;Data Source=|DataDirectory|/Data/reportsData.db"
//                };
//                SqlDataConnections.Add(newData);
//            }
//            SaveChanges();
//        }
//    }
//}
