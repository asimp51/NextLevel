using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class GetInternalAuditPlanChecklistForEditOutput
    {
		public CreateOrEditInternalAuditPlanChecklistDto InternalAuditPlanChecklist { get; set; }


    }
}