using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LTDesignations
{
    public class CreateOrEditLTDesignationModalViewModel
    {
       public CreateOrEditLTDesignationDto LTDesignation { get; set; }

	   
       
	   public bool IsEditMode => LTDesignation.Id.HasValue;
    }
}