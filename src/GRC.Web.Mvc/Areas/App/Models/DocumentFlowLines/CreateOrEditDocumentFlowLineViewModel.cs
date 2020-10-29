using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DocumentFlowLines
{
    public class CreateOrEditDocumentFlowLineModalViewModel
    {
       public CreateOrEditDocumentFlowLineDto DocumentFlowLine { get; set; }

	   
       
	   public bool IsEditMode => DocumentFlowLine.Id.HasValue;
    }
}