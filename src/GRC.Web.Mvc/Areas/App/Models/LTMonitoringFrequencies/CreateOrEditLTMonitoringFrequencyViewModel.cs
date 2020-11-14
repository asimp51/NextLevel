using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LTMonitoringFrequencies
{
    public class CreateOrEditLTMonitoringFrequencyViewModel
    {
       public CreateOrEditLTMonitoringFrequencyDto LTMonitoringFrequency { get; set; }

	   
       
	   public bool IsEditMode => LTMonitoringFrequency.Id.HasValue;
    }
}