using GRC.Dto;
using GRC.KPIManagement.Dtos;
using System.Threading.Tasks;

namespace GRC.KPIManagement.Exporting
{
    public interface IKPIReportPdfExporter
    {
        /// <summary>
        /// Exports KPI report to PDF file
        /// </summary>
        /// <param name="input">Report configuration</param>
        /// <param name="kpiData">KPI chart data for all selected KPIs</param>
        /// <returns>PDF file DTO</returns>
        Task<FileDto> ExportToPdf(ExportKPIReportToPdfInput input, GetKPIChartDataV2Output[] kpiData);
    }
}
