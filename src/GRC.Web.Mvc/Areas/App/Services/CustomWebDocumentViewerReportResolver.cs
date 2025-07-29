using DevExpress.DataAccess.ObjectBinding;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.Extensions;
using DevExpress.XtraReports.Web.WebDocumentViewer;
using GRC.Web.Areas.App.DataSources;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace GRC.Web.Areas.App.Services
{
    [AutoValidateAntiforgeryToken]
    public class CustomWebDocumentViewerReportResolver : WebDocumentViewerOperationLogger, IWebDocumentViewerReportResolver 
    {
        //IObjectDataSourceInjector DataSourceInjector { get; }
        //  ReportStorageWebExtension ReportStorageWebExtension { get; }

        //public CustomWebDocumentViewerReportResolver(ReportStorageWebExtension reportStorageWebExtension, IObjectDataSourceInjector dataSourceInjector)
        //{
        //    DataSourceInjector = dataSourceInjector ?? throw new ArgumentNullException(nameof(dataSourceInjector));
        //    ReportStorageWebExtension = reportStorageWebExtension ?? throw new ArgumentNullException(nameof(reportStorageWebExtension));
        //}
      


        public XtraReport Resolve(string reportEntry)
        {

           if (reportEntry.StartsWith("RiskReport"))
           {
                //var reportData = Task.Run(async () => await ReportStorageWebExtension.GetDataAsync(reportEntry)).Result;

                //using (MemoryStream ms = new MemoryStream(reportData))
                //{
                //    var report = XtraReport.FromStream(ms);
                //    DataSourceInjector.Process(report);
                //    return report;
                //}
                XtraReport rep = CreateReport(reportEntry);
                rep.DataSource = CreateObjectDataSource(reportEntry);
                return rep;
            }
            else
            {
                if (reportEntry.StartsWith("EmployeeReport"))
                {
                    XtraReport rep = CreateReport(reportEntry);
                    rep.DataSource = CreateObjectDataSource(reportEntry);
                    return rep;
                }
                return new XtraReport();

            }
        }
        //public XtraReport Resolve(string reportEntry)
        //{
        //    if (reportEntry.StartsWith("EmployeeReport"))
        //    {
        //        XtraReport rep = CreateReport(reportEntry);
        //        rep.DataSource = CreateObjectDataSource(reportEntry);
        //        return rep;
        //    }
        //    return new XtraReport();
        //}

        private object CreateObjectDataSource(string reportName)
        {
            if (reportName == "EmployeeReport")
            {
                ObjectDataSource dataSource = new ObjectDataSource();
                dataSource.Name = "EmployeeObjectDS";
                dataSource.DataSource = typeof(EmployeeList);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "Items";
                return dataSource;
            }
            else
            if (reportName.EndsWith("7"))
            {
                ObjectDataSource dataSource = new ObjectDataSource();
                dataSource.Name = "EmployeeObjectDS";
                dataSource.DataSource = typeof(EmployeeList);
                // Specify the parameter's default value.
                var parameter = new Parameter("noOfItems", typeof(int), 7);
                dataSource.Constructor = new ObjectConstructorInfo(parameter);
                dataSource.DataMember = "Items";
                return dataSource;
            }
            else
            if (reportName.EndsWith("Parameter"))
            {
                ObjectDataSource dataSource = new ObjectDataSource();
                dataSource.Name = "EmployeeObjectDS";
                dataSource.DataSource = typeof(EmployeeList);
                // Map data source parameter to report's parameter.
                var parameter = new Parameter()
                {
                    Name = "noOfItems",
                    Type = typeof(DevExpress.DataAccess.Expression),
                    Value = new DevExpress.DataAccess.Expression("?parameterNoOfItems", typeof(int))
                };
                dataSource.Constructor = new ObjectConstructorInfo(parameter);
                dataSource.DataMember = "Items";
                return dataSource;
            }
            else
            {
                ObjectDataSource dataSource = new ObjectDataSource();
                dataSource.Name = "EmployeeObjectDS";
                dataSource.DataSource = typeof(EmployeeList);
                var parameterNoOfItems = new Parameter("noOfItems", typeof(int), 12);
                dataSource.Parameters.Add(parameterNoOfItems);
                dataSource.Constructor = ObjectConstructorInfo.Default;
                dataSource.DataMember = "GetData";
                return dataSource;
            }
        }

        private XtraReport CreateReport(string reportEntry)
        {
            if (reportEntry.Contains("Parameter"))
            {
                XtraReport report = new PredefinedReports.SampleReport();
                DevExpress.XtraReports.Parameters.Parameter param =
                    new DevExpress.XtraReports.Parameters.Parameter()
                    {
                        Name = "parameterNoOfItems",
                        Type = typeof(int),
                        Value = 5
                    };
                param.Description = "Number of Items";
                report.Parameters.Add(param);
                report.RequestParameters = false;
                return report;
            }
            else
                return new PredefinedReports.SampleReport();
        }
    }
}
