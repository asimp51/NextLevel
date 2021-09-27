using GRC.Improvement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ProjectSubTypes
{
    public class CreateOrEditProjectSubTypeModalViewModel
    {
       public CreateOrEditProjectSubTypeDto ProjectSubType { get; set; }

	   		public string ProjectTypeName { get; set;}


       public List<ProjectSubTypeProjectTypeLookupTableDto> ProjectSubTypeProjectTypeList { get; set;}


	   public bool IsEditMode => ProjectSubType.Id.HasValue;
    }
}