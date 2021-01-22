using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEHazardSources
{
    public class CreateOrEditTblHSEHazardSourceViewModel
    {
       public CreateOrEditTblHSEHazardSourceDto TblHSEHazardSource { get; set; }

	   
       
	   public bool IsEditMode => TblHSEHazardSource.Id.HasValue;
    }
}