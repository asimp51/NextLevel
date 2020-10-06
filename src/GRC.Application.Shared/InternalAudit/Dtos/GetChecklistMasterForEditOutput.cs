using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class GetChecklistMasterForEditOutput
    {
		public CreateOrEditChecklistMasterDto ChecklistMaster { get; set; }


    }
}