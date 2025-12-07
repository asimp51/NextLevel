using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Globalization;

namespace GRC.Web.Startup
{
    /// <summary>
    /// Custom DateTime converter that safely handles dates outside UmAlQura calendar range
    /// when Arabic culture is selected.
    /// </summary>
    public class SafeUmAlQuraDateTimeConverter : IsoDateTimeConverter
    {
        // UmAlQura calendar valid range: 04/30/1900 to 11/16/2077 (Gregorian)
        private static readonly DateTime MinUmAlQuraDate = new DateTime(1900, 4, 30);
        private static readonly DateTime MaxUmAlQuraDate = new DateTime(2077, 11, 16);

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is DateTime dateTime)
            {
                // Check if date is outside UmAlQura range
                if (dateTime < MinUmAlQuraDate || dateTime > MaxUmAlQuraDate || dateTime == DateTime.MinValue)
                {
                    // Use Gregorian calendar for dates outside valid range
                    var originalCulture = Culture;
                    Culture = CultureInfo.InvariantCulture;
                    base.WriteJson(writer, value, serializer);
                    Culture = originalCulture;
                }
                else
                {
                    // Use default culture (may be Arabic with UmAlQura)
                    base.WriteJson(writer, value, serializer);
                }
            }
            else
            {
                base.WriteJson(writer, value, serializer);
            }
        }
    }
}
