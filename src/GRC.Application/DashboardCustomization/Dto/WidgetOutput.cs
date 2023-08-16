using System.Collections.Generic;

namespace GRC.DashboardCustomization.Dto
{
    public class WidgetOutput
    {
        public string Id { get; }
        public string Guid { get; }
        public string Name { get; }

        public string Description { get; }

        public List<WidgetFilterOutput> Filters { get; set; }

        public WidgetOutput(string guid,string id, string name, string description, List<WidgetFilterOutput> filters = null)
        {
            Guid = guid;
            Id = id;
            Name = name;
            Description = description;
            Filters = filters;
        }
    }
}