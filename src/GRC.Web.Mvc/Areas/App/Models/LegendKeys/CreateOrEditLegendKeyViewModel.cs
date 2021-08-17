using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LegendKeys
{
    public class CreateOrEditLegendKeyViewModel
    {
       public CreateOrEditLegendKeyDto LegendKey { get; set; }

	   
       
	   public bool IsEditMode => LegendKey.Id.HasValue;
    }
}