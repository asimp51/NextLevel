using GRC.Improvement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ImprovementProjects
{
    public class CreateOrEditImprovementProjectViewModel
    {
       public CreateOrEditImprovementProjectDto ImprovementProject { get; set; }

	   		public string TblTeamTeamName { get; set;}

		public string UserName { get; set;}

		public string UserName2 { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName3 { get; set;}

		public string ProjectTypeName { get; set;}

		public string ProjectSubTypeName { get; set;}


       public List<ImprovementProjectTblTeamLookupTableDto> ImprovementProjectTblTeamList { get; set;}

public List<ImprovementProjectUserLookupTableDto> ImprovementProjectUserList { get; set;}

public List<ImprovementProjectOrganizationUnitLookupTableDto> ImprovementProjectOrganizationUnitList { get; set;}

public List<ImprovementProjectProjectTypeLookupTableDto> ImprovementProjectProjectTypeList { get; set;}

public List<ImprovementProjectProjectSubTypeLookupTableDto> ImprovementProjectProjectSubTypeList { get; set;}


	   public bool IsEditMode => ImprovementProject.Id.HasValue;
    }
}