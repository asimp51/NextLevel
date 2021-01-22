using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEnvironmentalImpacts
{
    public class CreateOrEditTblHSEEnvironmentalImpactViewModel
    {
       public CreateOrEditTblHSEEnvironmentalImpactDto TblHSEEnvironmentalImpact { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEnvironmentalImpact.Id.HasValue;
    }
}