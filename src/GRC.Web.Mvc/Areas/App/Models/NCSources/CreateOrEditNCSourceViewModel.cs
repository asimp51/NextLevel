using GRC.CAR.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.NCSources
{
    public class CreateOrEditNCSourceModalViewModel
    {
       public CreateOrEditNCSourceDto NCSource { get; set; }

	   
       
	   public bool IsEditMode => NCSource.Id.HasValue;
    }
}