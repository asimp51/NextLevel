using GRC.RiskManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RiskMatrixes
{
    public class CreateOrEditRiskMatrixViewModel
    {
       public CreateOrEditRiskMatrixDto RiskMatrix { get; set; }

	   
       
	   public bool IsEditMode => RiskMatrix.Id.HasValue;
    }
}