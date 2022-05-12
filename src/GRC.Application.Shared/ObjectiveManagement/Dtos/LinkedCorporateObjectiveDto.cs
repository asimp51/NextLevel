
using System;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class LinkedCorporateObjectiveDto : EntityDto
    {

        public int? ObjectiveId { get; set; }

        public int? CorporateObjectiveId { get; set; }


    }
}