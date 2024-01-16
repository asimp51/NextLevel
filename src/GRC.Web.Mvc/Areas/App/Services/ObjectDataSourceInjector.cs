using DevExpress.DataAccess.ObjectBinding;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace GRC.Web.Areas.App.Services
{
    public interface IObjectDataSourceInjector
    {
        public void Process(XtraReport report);
    }

   public class ObjectDataSourceInjector : IObjectDataSourceInjector
    {
        IServiceProvider ServiceProvider { get; }

        public ObjectDataSourceInjector(IServiceProvider serviceProvider)
        {
            ServiceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        public void Process(XtraReport report)
        {
            foreach (var ods in DataSourceManager.GetDataSources<ObjectDataSource>(report, includeSubReports: true))
            {
                if (ods.DataSource is Type dataSourceType)
                {
                    ods.DataSource = ServiceProvider.GetRequiredService(dataSourceType);
                }
            }
        }
    }
}
