using GRC.Common.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Reports
{
    public class CreateOrEditReportViewModel
    {
        public CreateOrEditReportDto Report { get; set; }

        public string UserName { get; set; }

        public List<ReportUserLookupTableDto> ReportUserList { get; set; }

        public bool IsEditMode => Report.Id.HasValue;
    }
}