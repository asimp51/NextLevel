using GRC.Inspection.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using GRC.RiskManagement.Dtos;

namespace GRC.Web.Areas.App.Models.IncidentInjuries
{
    public class CreateOrEditIncidentInjuryViewModel
    {
       public CreateOrEditIncidentInjuryDto IncidentInjury { get; set; }
        public List<CreateOrEditIncidentInjuryDto> IncidentInjuries { get; set; }

        public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string LTDesignationDesignationTitle { get; set;}

		public string BodyPartBodyName { get; set;}

		public string InjuryNatureInjuryNatureName { get; set;}

		public string IncidentTreatmentName { get; set;}

		public string InjuryClassificationName { get; set;}

		public string IncidentIncidentName { get; set;}


        public IEnumerable<Employee> IncidentInjuryUserList { get; set;}

public IEnumerable<SelectListItem> IncidentInjuryOrganizationUnitList { get; set;}

public List<IncidentInjuryLTDesignationLookupTableDto> IncidentInjuryLTDesignationList { get; set;}

public List<IncidentInjuryBodyPartLookupTableDto> IncidentInjuryBodyPartList { get; set;}

public List<IncidentInjuryInjuryNatureLookupTableDto> IncidentInjuryInjuryNatureList { get; set;}

public List<IncidentInjuryIncidentTreatmentLookupTableDto> IncidentInjuryIncidentTreatmentList { get; set;}

public List<IncidentInjuryInjuryClassificationLookupTableDto> IncidentInjuryInjuryClassificationList { get; set;}

public List<IncidentInjuryIncidentLookupTableDto> IncidentInjuryIncidentList { get; set;}
		public List<SelectListItem> SexType { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Male" },
		new SelectListItem { Value = "2", Text = "Female" },
        new SelectListItem { Value = "3", Text = "Rather not say" },




    };
        public virtual string InjuryNatureData { get; set; }

        public virtual string IncidentTreatmentData { get; set; }

        public virtual string BodyPartData { get; set; }
    }
}