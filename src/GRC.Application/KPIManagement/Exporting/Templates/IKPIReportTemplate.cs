using GRC.KPIManagement.Dtos;
using System.Text;
using System.Threading.Tasks;

namespace GRC.KPIManagement.Exporting.Templates
{
    /// <summary>
    /// Interface for KPI report templates
    /// </summary>
    public interface IKPIReportTemplate
    {
        /// <summary>
        /// Generate HTML content for the report
        /// </summary>
        /// <param name="input">Report input parameters</param>
        /// <param name="kpiData">KPI chart data</param>
        /// <returns>HTML content as string</returns>
        Task<string> GenerateHtml(ExportKPIReportToPdfInput input, KPIHighchartsDataDto[] kpiData);

        /// <summary>
        /// Template name
        /// </summary>
        string TemplateName { get; }

        /// <summary>
        /// Template description
        /// </summary>
        string Description { get; }
    }
}
