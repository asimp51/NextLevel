using System.ComponentModel;

namespace GRC.Web.Areas.App.Models.RiskHazards
{
    /// <summary>
    /// Enum for Risk Data Section Types
    /// Used to identify which section of risk data to load/display
    /// </summary>
    public enum RiskDataType
    {
        /// <summary>
        /// Risk Cause Analysis Section
        /// </summary>
        [Description("Cause")]
        Cause = 1,

        /// <summary>
        /// Risk Consequence Analysis Section
        /// </summary>
        [Description("Consequence")]
        Consequence = 2,

        /// <summary>
        /// Post Mitigation Risk Analysis Section
        /// </summary>
        [Description("Post Mitigation")]
        PostMitigation = 3,

        /// <summary>
        /// Risk Control Measures Section
        /// </summary>
        [Description("Control")]
        Control = 4,

        /// <summary>
        /// Risk Mitigation Actions Section
        /// </summary>
        [Description("Mitigation")]
        Mitigation = 5
    }
}
