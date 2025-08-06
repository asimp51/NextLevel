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
       
    }
}
