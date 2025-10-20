using System;

namespace GRC.Application.KPIManagement
{
    /// <summary>
    /// Helper class for KPI Metric display values
    /// Maps Metric ID to display text based on your MetricList
    /// </summary>
    public static class KPIMetricHelper
    {
        /// <summary>
        /// Get display value for metric
        /// </summary>
        /// <param name="metricId">Metric ID from dropdown (1-25)</param>
        /// <param name="metricName">Custom metric name (when metricId = 25)</param>
        /// <returns>Display text for the metric (e.g., "%", "$", "visitors")</returns>
        public static string GetMetricDisplayValue(int? metricId, string metricName)
        {
            if (metricId == null) return "";

            switch (metricId)
            {
                // Percentage
                case 1: return "%";

                // Currency Symbols
                case 2: return "$";
                case 3: return "€";
                case 4: return "£";
                case 5: return "¥";

                // Currency Codes
                case 6: return "USD";
                case 7: return "EUR";
                case 8: return "GBP";

                // Currency Names
                case 9: return "dollars";
                case 10: return "euros";
                case 11: return "pounds";

                // Units
                case 12: return "answers";
                case 13: return "articles";
                case 14: return "clients";
                case 15: return "items";
                case 16: return "meetings";
                case 17: return "NPS";
                case 18: return "people";
                case 19: return "persons";
                case 20: return "posts";
                case 21: return "projects";
                case 22: return "signups";
                case 23: return "trials";
                case 24: return "visitors";

                // Other/Custom
                case 25: return metricName ?? "Other";

                default: return metricName ?? "";
            }
        }

        /// <summary>
        /// Format KPI value with metric
        /// </summary>
        /// <param name="value">KPI value</param>
        /// <param name="metricId">Metric ID</param>
        /// <param name="metricName">Custom metric name</param>
        /// <returns>Formatted string (e.g., "85%", "$150,000", "5,000 visitors")</returns>
        public static string FormatValueWithMetric(decimal? value, int? metricId, string metricName)
        {
            if (value == null) return "-";

            var metric = GetMetricDisplayValue(metricId, metricName);
            var formattedValue = value.Value.ToString("N2"); // Format with commas and 2 decimals

            // Currency symbols go before the value
            if (metricId >= 2 && metricId <= 5)
            {
                return $"{metric}{formattedValue}";  // e.g., "$150,000.00"
            }
            // Percentage goes after without space
            else if (metricId == 1)
            {
                return $"{formattedValue}{metric}";  // e.g., "85.00%"
            }
            // Everything else goes after with space
            else if (!string.IsNullOrEmpty(metric))
            {
                return $"{formattedValue} {metric}"; // e.g., "5,000.00 visitors"
            }

            return formattedValue;
        }

        /// <summary>
        /// Get metric group name
        /// </summary>
        public static string GetMetricGroup(int? metricId)
        {
            if (metricId == null) return "";

            if (metricId == 1) return "Percentage";
            if (metricId >= 2 && metricId <= 11) return "Currency";
            if (metricId >= 12 && metricId <= 24) return "Units";
            if (metricId == 25) return "Other";

            return "";
        }
    }
}
