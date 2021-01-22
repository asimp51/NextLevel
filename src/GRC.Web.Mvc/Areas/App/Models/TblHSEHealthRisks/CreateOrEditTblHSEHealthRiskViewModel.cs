using GRC.HSE.Master.Planning.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEHealthRisks
{
    public class CreateOrEditTblHSEHealthRiskViewModel
    {
       public CreateOrEditTblHSEHealthRiskDto TblHSEHealthRisk { get; set; }

	   
       
	   public bool IsEditMode => TblHSEHealthRisk.Id.HasValue;
    }
}