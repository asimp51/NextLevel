using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LTProcesses
{
    public class CreateOrEditLTProcessViewModel
    {
       public CreateOrEditLTProcessDto LTProcess { get; set; }

	   
       
	   public bool IsEditMode => LTProcess.Id.HasValue;
    }
}