using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DisposalMethods
{
    public class CreateOrEditDisposalMethodViewModel
    {
       public CreateOrEditDisposalMethodDto DisposalMethod { get; set; }

	   
       
	   public bool IsEditMode => DisposalMethod.Id.HasValue;
    }
}