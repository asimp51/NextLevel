using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetLinkedCorporateObjectiveForEditOutput
    {
        public CreateOrEditLinkedCorporateObjectiveDto LinkedCorporateObjective { get; set; }

        public string ObjectiveDescription { get; set; }

        public string CorporateObjectiveObjective { get; set; }


    }
}