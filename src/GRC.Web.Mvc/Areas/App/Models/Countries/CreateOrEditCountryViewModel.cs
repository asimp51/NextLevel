using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Countries
{
    public class CreateOrEditCountryModalViewModel
    {
       public CreateOrEditCountryDto Country { get; set; }

	   
       
	   public bool IsEditMode => Country.Id.HasValue;
    }
}