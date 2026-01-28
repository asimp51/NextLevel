using GRC.MRM.Dtos;
using System;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Inspections
{
    public class SendToInternalViewModel
    {
        public int InspectionId { get; set; }
        public string NcId { get; set; }
        public string NcTitle { get; set; }
        public IEnumerable<Employee> EmployeeList { get; set; } = new List<Employee>();
    }
}
