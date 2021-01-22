using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEnvironmentalAspects
{
    public class CreateOrEditTblHSEEnvironmentalAspectViewModel
    {
       public CreateOrEditTblHSEEnvironmentalAspectDto TblHSEEnvironmentalAspect { get; set; }

	   
       
	   public bool IsEditMode => TblHSEEnvironmentalAspect.Id.HasValue;
    }
}