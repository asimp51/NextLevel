using GRC.Test.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Testers
{
    public class CreateOrEditTesterViewModel
    {
       public CreateOrEditTesterDto Tester { get; set; }

	   
       
	   public bool IsEditMode => Tester.Id.HasValue;
    }
}