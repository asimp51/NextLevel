
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.MRM.Dtos;
using System.Collections.Generic;
using GRC.Sessions.Dto;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditObjectiveDto : EntityDto<int?>
    {
        public bool IsEdit { get; set; }

        public string Description { get; set; }
		public  string ObjectiveCode { get; set; }

        public virtual string CurrencyName { get; set; }

        public virtual int? Currency { get; set; }
        public virtual decimal? BudgetAllocated { get; set; }

        public virtual decimal? BudgetForcast { get; set; }
        public virtual decimal? BudgetUtilized { get; set; }
        public virtual decimal? BudgetAvailable { get; set; }
        public bool IsArchieve { get; set; }
        public virtual bool IsLinked { get; set; }
        public virtual bool IsLinkedToStrategy { get; set; }
        public virtual bool IsLinkedToUN { get; set; }

        public virtual bool IsLinkedToObjective { get; set; }

		public virtual bool Favorite { get; set; }

		public virtual string Score { get; set; }

		public virtual string ObjectivePeriod { get; set; }


		public DateTime? FromDate { get; set; }
		
		
		public DateTime? ToDate { get; set; }

		public string FromDateS { get; set; }


		public string ToDateS { get; set; }

		public int? IsQuarterly { get; set; }
		
		
		public int? Progress { get; set; } = 0;
		
		
		public int? IsTeam { get; set; }
		
		
		 public int? ObjectiveLevelId { get; set; }
		public string ObjectiveLevelName{ get; set; }


		public long? OrganizationUnitId { get; set; }

		public string  DepartmentName { get; set; }


		public long? UserId { get; set; }

		public string ResposibleName { get; set; }

        public  int? Type { get; set; }

        public int? TeamId { get; set; }

		public string TeamName { get; set; }

        public virtual string Title { get; set; }

        public  int? ResultType { get; set; }

        public virtual string ResultTypeName { get; set; }

        public virtual string StartValue { get; set; }

        public virtual string TargetValue { get; set; }

        public virtual int? Status { get; set; }


        public virtual DateTime? DueDate { get; set; }
        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }
        public virtual int? Duration { get; set; }


        public virtual long? AssignedTo { get; set; }

      

        public virtual int? ParentId { get; set; }


        public virtual int? LookAhead { get; set; }


        public int[] CorporateObjectives { get; set; }
		public List<int> LinkedObjective { get; set; }
		public List<int> UNLinkedObjective { get; set; }

        public List<CreateOrEditObjectiveDto> Perspective { get; set; }
        public List<CreateOrEditStrategicObjectiveDto> StrategicObjective { get; set; }

        public List<CreateOrEditKeyResultDto> agendaTask { get; set; }
 

        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

		public string GetLogoUrl(string appPath, string logoSkin)
		{
			if (LoginInformations?.Tenant?.LogoId == null)
			{
				return appPath + $"Common/Images/thinkproxlogo.png";
			}

			//id parameter is used to prevent caching only.
			return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
		}
	}

    public class CreateOrEditObjectiveDto1 : AuditedEntityDto<int?>
    {

        public string Description { get; set; }
        public string ObjectiveCode { get; set; }

        public virtual string CurrencyName { get; set; }

        public virtual int? Currency { get; set; }
        public virtual decimal? BudgetAllocated { get; set; }

        public virtual decimal? BudgetForcast { get; set; }
        public virtual decimal? BudgetUtilized { get; set; }
        public virtual decimal? BudgetAvailable { get; set; }
        public bool IsArchieve { get; set; }
        public virtual bool IsLinked { get; set; }
        public virtual bool IsLinkedToStrategy { get; set; }
        public virtual bool IsLinkedToUN { get; set; }

        public virtual bool IsLinkedToObjective { get; set; }

        public virtual bool Favorite { get; set; }

        public virtual string Score { get; set; }

        public virtual string ObjectivePeriod { get; set; }


        public DateTime? FromDate { get; set; }


        public DateTime? ToDate { get; set; }

        public string FromDateS { get; set; }


        public string ToDateS { get; set; }

        public int? IsQuarterly { get; set; }


        public int? Progress { get; set; }


        public int? IsTeam { get; set; }


        public int? ObjectiveLevelId { get; set; }
        public string ObjectiveLevelName { get; set; }


        public long? OrganizationUnitId { get; set; }

        public string DepartmentName { get; set; }


        public long? UserId { get; set; }

        public string ResposibleName { get; set; }

        public int? Type { get; set; }

        public int? TeamId { get; set; }

        public string TeamName { get; set; }

        public virtual string Title { get; set; }

        public int? ResultType { get; set; }

        public virtual string ResultTypeName { get; set; }

        public virtual string StartValue { get; set; }

        public virtual string TargetValue { get; set; }

        public virtual int? Status { get; set; }


        public virtual DateTime? DueDate { get; set; }
        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }
        public virtual int? Duration { get; set; }


        public virtual long? AssignedTo { get; set; }



        public virtual int? ParentId { get; set; }


        public virtual int? LookAhead { get; set; }


        public int[] CorporateObjectives { get; set; }
        public List<int> LinkedObjective { get; set; }
        public List<int> UNLinkedObjective { get; set; }

        public List<CreateOrEditObjectiveDto> Perspective { get; set; }
        public List<CreateOrEditStrategicObjectiveDto> StrategicObjective { get; set; }

        public List<CreateOrEditKeyResultDto> agendaTask { get; set; }


        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

        public string GetLogoUrl(string appPath, string logoSkin)
        {
            if (LoginInformations?.Tenant?.LogoId == null)
            {
                return appPath + $"Common/Images/thinkproxlogo.png";
            }

            //id parameter is used to prevent caching only.
            return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
        }
    }

    public class CreateOrEditPerspectiveDto : EntityDto<int?>
    {

        public string Description { get; set; }
       
        public virtual int? Duration { get; set; }


      



        public virtual int? ParentId { get; set; }


        public virtual int? LookAhead { get; set; }


        public int[] CorporateObjectives { get; set; }
        public List<int> LinkedObjective { get; set; }
        public List<int> UNLinkedObjective { get; set; }

        public List<CreateOrEditObjectiveDto> Perspective { get; set; }


        
    }

    public class CreateOrEditStrategicObjectiveDto : EntityDto<int?>
    {

        public string Description { get; set; }

        public virtual int? Duration { get; set; }


        public DateTime? FromDate { get; set; }


        public DateTime? ToDate { get; set; }

        public string FromDateS { get; set; }


        public string ToDateS { get; set; }




        public virtual int? ParentId { get; set; }


        public virtual string Title { get; set; }


      



    }


    public class ProgressObjectiveDto : EntityDto<int?>
	{
        public int? Progress { get; set; }

    }
    public class Parent
	{

		public string name { get; set; }
		public List<Parent> children { get; set; }

	}

	public class Hierarchy 
	{

		public string head { get; set; }


		public int id { get; set; }


		public string contents { get; set; }


		public List<Hierarchy> children { get; set; }


	}

}