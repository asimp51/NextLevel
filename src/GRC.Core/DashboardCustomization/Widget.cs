using System;

namespace GRC.DashboardCustomization
{
    public class Widget
    {
        public  string Guid { get; set; }

        public string WidgetId { get; set; }

        public byte Height { get; set; }

        public byte Width { get; set; }

        public byte PositionX { get; set; }

        public byte PositionY { get; set; }
    }
}
