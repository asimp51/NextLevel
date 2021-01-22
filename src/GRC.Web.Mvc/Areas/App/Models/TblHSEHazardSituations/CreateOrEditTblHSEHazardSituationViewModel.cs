using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEHazardSituations
{
    public class CreateOrEditTblHSEHazardSituationViewModel
    {
       public CreateOrEditTblHSEHazardSituationDto TblHSEHazardSituation { get; set; }

	   
       
	   public bool IsEditMode => TblHSEHazardSituation.Id.HasValue;
    }
}