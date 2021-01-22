using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEAspectSituations
{
    public class CreateOrEditTblHSEAspectSituationViewModel
    {
       public CreateOrEditTblHSEAspectSituationDto TblHSEAspectSituation { get; set; }

	   
       
	   public bool IsEditMode => TblHSEAspectSituation.Id.HasValue;
    }
}