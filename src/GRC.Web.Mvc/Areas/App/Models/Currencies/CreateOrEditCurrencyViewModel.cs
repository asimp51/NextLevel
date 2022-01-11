using GRC.Inpection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Currencies
{
    public class CreateOrEditCurrencyModalViewModel
    {
       public CreateOrEditCurrencyDto Currency { get; set; }

	   
       
	   public bool IsEditMode => Currency.Id.HasValue;
    }
}