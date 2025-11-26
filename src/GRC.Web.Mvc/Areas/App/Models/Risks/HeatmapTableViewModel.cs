using GRC.Web.Areas.App.Models.RiskMatrixes;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Risks
{
    public class HeatmapTableViewModel
    {
        /// <summary>
        /// The risk matrix configuration (likelihood, consequences, legend keys)
        /// </summary>
        public RiskMatrixViewModel MatrixModel { get; set; }

        /// <summary>
        /// The risk count data for this specific heatmap
        /// </summary>
        public IEnumerable<dynamic> RiskData { get; set; }

        /// <summary>
        /// The field name to use for filtering (BaseMatrixScore, ResidualMatrixScore, CurrentMatrixScore)
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// The tab identifier (inherent, residual, current)
        /// </summary>
        public string TabId { get; set; }

        /// <summary>
        /// Whether to use JSON rendering mode
        /// </summary>
        public bool IsJson { get; set; }
    }
}
