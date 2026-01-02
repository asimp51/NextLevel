using System.Collections.Generic;
using System.Threading.Tasks;
using GRC.RiskManagement.Dtos;

namespace GRC.Application.RiskManagement
{
    /// <summary>
    /// Service interface for calculating enterprise risk exposure at category level
    /// </summary>
    public interface IExposureCalculatorService
    {
        /// <summary>
        /// Get Category Exposure Heatmap for all risk categories
        /// Returns aggregated exposure data for dashboard display
        /// </summary>
        /// <returns>List of CategoryExposureDto ordered by exposure score (highest first)</returns>
        Task<List<CategoryExposureDto>> GetCategoryExposureHeatmapAsync();

        /// <summary>
        /// Get exposure data for a single risk category
        /// </summary>
        /// <param name="riskTypeId">RiskType ID (category)</param>
        /// <returns>CategoryExposureDto with aggregated metrics</returns>
        Task<CategoryExposureDto> GetCategoryExposureAsync(int riskTypeId);
    }
}
