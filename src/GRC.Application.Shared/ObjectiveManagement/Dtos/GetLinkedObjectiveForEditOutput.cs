using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetLinkedObjectiveForEditOutput
    {
		public CreateOrEditLinkedObjectiveDto LinkedObjective { get; set; }

		public string ObjectiveDescription { get; set;}


    }
}