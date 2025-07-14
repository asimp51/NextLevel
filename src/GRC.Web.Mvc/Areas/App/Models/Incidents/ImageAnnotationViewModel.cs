using System;

namespace GRC.Web.Areas.App.Models.Incidents
{
    public class ImageAnnotationViewModel
    {
        public string ImageUrl { get; set; }
        public string ImageName { get; set; }
        public int IncidentId { get; set; }
        public string AnnotationData { get; set; }
    }
}