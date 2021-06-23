
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.MRM.Dtos;
using System.Collections.Generic;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditObjectiveDto : EntityDto<int?>
    {

		public string Description { get; set; }
		
		
		public bool IsArchieve { get; set; }
		
		
		public string Score { get; set; }
		
		
		public int? ObjectivePeriod { get; set; }
		
		
		public DateTime? FromDate { get; set; }
		
		
		public DateTime? ToDate { get; set; }
		
		
		public bool IsQuarterly { get; set; }
		
		
		public int? Progress { get; set; }
		
		
		public bool IsTeam { get; set; }
		
		
		 public int? ObjectiveLevelId { get; set; }
		public string ObjectiveLevelName{ get; set; }


		public long OrganizationUnitId { get; set; }

		public string  DepartmentName { get; set; }


		public long UserId { get; set; }

		public string ResposibleName { get; set; }


		public int? TeamId { get; set; }

		public string TeamName { get; set; }


		public List<CreateOrEditAgendaTaskDto> agendaTask { get; set; }


	}



	public class Hierarchy 
	{

		public string head { get; set; }


		public int id { get; set; }


		public string contents { get; set; }


		public List<Hierarchy> children { get; set; }


	}

}