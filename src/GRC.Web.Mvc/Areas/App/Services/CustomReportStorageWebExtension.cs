using Abp.Application.Services.Dto;
using Abp.Runtime.Session;
using DevExpress.ReportServer.ServiceModel.DataContracts;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.Extensions;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.InternalAudit;
using GRC.RiskManagement;
using GRC.Web.Areas.App.PredefinedReports;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace GRC.Web.Areas.App.Services
{
    [IgnoreAntiforgeryToken]
    public class CustomReportStorageWebExtension : ReportStorageWebExtension
    {
        string ReportDirectory;
        const string FileExtension = ".repx";
        public static string _url { get; set; }
        private readonly IReportsAppService _reportsAppService;
        public IAbpSession AbpSession { get; set; }
        private readonly IHostEnvironment _env;

        private readonly IRisksAppService _risksAppService;
        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;

        public CustomReportStorageWebExtension(IHostEnvironment env, IInternalAuditSchedulesAppService internalAuditSchedulesAppService, IRisksAppService risksAppService, IReportsAppService reportsAppService)
        {
            //ReportDirectory = Path.Combine(env.ContentRootPath, "Reports");
            //if (!Directory.Exists(ReportDirectory))
            //{
            //    Directory.CreateDirectory(ReportDirectory);
            //}
            _env = env;
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;
            _risksAppService = risksAppService;
            _reportsAppService = reportsAppService;
            AbpSession = NullAbpSession.Instance;
            ReportDirectory = Path.Combine(env.ContentRootPath + "\\wwwroot", "Reports");
            if (!Directory.Exists(ReportDirectory))
            {
                Directory.CreateDirectory(ReportDirectory);
            }

        }

        private bool IsWithinReportsFolder(string url, string folder)
        {
            var rootDirectory = new DirectoryInfo(folder);
            var fileInfo = new FileInfo(Path.Combine(folder, url));
            return fileInfo.Directory.FullName.ToLower().StartsWith(rootDirectory.FullName.ToLower());
        }

        public override bool CanSetData(string url)
        {
            // Determines whether or not it is possible to store a report by a given URL. 
            // For instance, make the CanSetData method return false for reports that should be read-only in your storage. 
            // This method is called only for valid URLs (i.e., if the IsValidUrl method returned true) before the SetData method is called.

            return true;
        }

        public override bool IsValidUrl(string url)
        {
            // Determines whether or not the URL passed to the current Report Storage is valid. 
            // For instance, implement your own logic to prohibit URLs that contain white spaces or some other special characters. 
            // This method is called before the CanSetData and GetData methods.

            return Path.GetFileName(url) == url;
        }

        public override async Task<byte[]> GetDataAsync(string url)
        {
            //var data= url.Split(',');
            //var Tchk = AbpSession.TenantId;
            //var Uchk = AbpSession.UserId;

            GetReportForViewDto getReportForEditOutput;

            if (url == "1")
            {

                getReportForEditOutput = await _risksAppService.GetReport();
                if (getReportForEditOutput != null)
                {
                    return getReportForEditOutput.Report.ReportLayout;

                }
                //else
                //{
                //    try
                //    {
                //        if (Directory.EnumerateFiles(ReportDirectory).Select(Path.GetFileNameWithoutExtension).Contains(url))
                //        {
                //            return File.ReadAllBytes(Path.Combine(ReportDirectory, url + FileExtension));
                //        }
                //        if (ReportsFactory.Reports.ContainsKey(url))
                //        {
                //            using (MemoryStream ms = new MemoryStream())
                //            {
                //                ReportsFactory.Reports[url]().SaveLayoutToXml(ms);
                //                return ms.ToArray();
                //            }
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        throw new DevExpress.XtraReports.Web.ClientControls.FaultException("Could not get report data.", ex);
                //    }

                //}
            }
            else if (url == "3")
            {

                getReportForEditOutput = await _internalAuditSchedulesAppService.GetReport();
                if (getReportForEditOutput != null)
                {
                    return getReportForEditOutput.Report.ReportLayout;

                }
            }
            // Returns report layout data stored in a Report Storage using the specified URL. 
            // This method is called only for valid URLs after the IsValidUrl method is called.
            throw new DevExpress.XtraReports.Web.ClientControls.FaultException(string.Format("Could not find report '{0}'.", url));
        }

        public override async Task<Dictionary<string, string>> GetUrlsAsync()
        {
            var Tchk = AbpSession.TenantId;
            var Uchk = AbpSession.UserId;
            var reportData = await _reportsAppService.GetAll();
            var reports = reportData;
            //     return  reports.ToDictionary(x => x.Report.Id.ToString(), y => y.Report.Title);
            return reports.ToDictionary(x => x.Report.Id.ToString(), y => y.Report.Title);

        }
        public override async Task SetDataAsync(XtraReport report, string url)
        {
            var Tchk = AbpSession.TenantId;
            var Uchk = AbpSession.UserId;
            _url = url;
            int numericValue;
            bool isNumber = int.TryParse(url, out numericValue);
            if (isNumber)
            {
                var newReport = new CreateOrEditReportDto() { Id = Convert.ToInt16(url), ReportLayout = ReportToByteArray(report), UserId = Uchk };

                await _reportsAppService.CreateOrEdit(newReport);
            }
            else
            {
                var newReport = new CreateOrEditReportDto() { Title = url, ReportLayout = ReportToByteArray(report), UserId = Uchk };

                await _reportsAppService.CreateOrEdit(newReport);

            }

        }


        public override async Task<string> SetNewDataAsync(XtraReport report, string defaultUrl)
        {
            var Tchk = AbpSession.TenantId;
            var Uchk = AbpSession.UserId;
            _url = defaultUrl;
            int numericValue;
            bool isNumber = int.TryParse(defaultUrl, out numericValue);
            if (isNumber)
            {
                var newReport = new CreateOrEditReportDto() { Id = Convert.ToInt16(defaultUrl), ReportLayout = ReportToByteArray(report), UserId = Uchk };

                var Id = await _reportsAppService.CreateOrEdit(newReport);
                return Id.ToString();
            }
            else
            {
                var newReport = new CreateOrEditReportDto() { Title = defaultUrl, ReportLayout = ReportToByteArray(report), UserId = Uchk };

                var Id = await _reportsAppService.CreateOrEdit(newReport);
                return Id.ToString();
            }
        }

        public byte[] ReportToByteArray(XtraReport report)
        {
            //using (var stream = new FileStream(ReportDirectory, FileMode.Create))
            //{
            //    report.SaveLayoutToXml(stream);
            //}
            //var filePath = Path.Combine(ReportDirectory, _url + FileExtension);
            //using (var stream = new FileStream(filePath, FileMode.Create))
            //{
            //    report.SaveLayoutToXml(stream);
            //}
            using (var memoryStream = new MemoryStream())
            {
                report.SaveLayoutToXml(memoryStream);
                return memoryStream.ToArray();
            }
        }
    }

}
