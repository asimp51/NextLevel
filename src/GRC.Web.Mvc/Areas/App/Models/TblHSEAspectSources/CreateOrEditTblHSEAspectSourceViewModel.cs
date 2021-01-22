using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEAspectSources
{
    public class CreateOrEditTblHSEAspectSourceViewModel
    {
       public CreateOrEditTblHSEAspectSourceDto TblHSEAspectSource { get; set; }

	   
       
	   public bool IsEditMode => TblHSEAspectSource.Id.HasValue;
    }
}