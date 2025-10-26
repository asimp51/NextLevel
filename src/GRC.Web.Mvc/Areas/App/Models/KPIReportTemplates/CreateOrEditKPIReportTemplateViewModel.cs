using GRC.KPIManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.KPIReportTemplates
{
    public class CreateOrEditKPIReportTemplateModalViewModel
    {
        public CreateOrEditKPIReportTemplateDto KPIReportTemplate { get; set; }

        public string UserName { get; set; }

        public List<KPIReportTemplateUserLookupTableDto> KPIReportTemplateUserList { get; set; }

        public bool IsEditMode => KPIReportTemplate.Id.HasValue;
    }
}