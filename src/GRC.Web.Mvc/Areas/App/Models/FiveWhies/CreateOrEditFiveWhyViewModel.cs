using GRC.CAR.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.FiveWhies
{
    public class CreateOrEditFiveWhyModalViewModel
    {
       public CreateOrEditFiveWhyDto FiveWhy { get; set; }

	   
       
	   public bool IsEditMode => FiveWhy.Id.HasValue;
    }
    public class FiveWhyForEditOutput
    {
        public string Html { get; set; }
        public int Type { get; set; }


    }
}