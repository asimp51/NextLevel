using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentCountAndPercentageDto
    {
        public int? TotalIncidentCount { get; set; }
        public int? TaskCount { get; set; }
       
        public double? LWD { get; set; }
        public double IncidentPercentage { get; set; }
        public int IsArrow { get; set; }
        public int IsTaskArrow { get; set; }
        public double IncidentTaskPercentage { get; set; }
        public int IsLwdArrow { get; set; }
        public double IncidentLWDPercentage { get; set; }
    }
}
