using GRC.HSE.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEMSDSTypes
{
    public class CreateOrEditTblHSEMSDSTypeViewModel
    {
       public CreateOrEditTblHSEMSDSTypeDto TblHSEMSDSType { get; set; }

	   
       
	   public bool IsEditMode => TblHSEMSDSType.Id.HasValue;
    }
}