using GRC.QMS.Master.Operations.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSChangeTypes
{
    public class CreateOrEditTblQMSChangeTypeViewModel
    {
       public CreateOrEditTblQMSChangeTypeDto TblQMSChangeType { get; set; }

	   
       
	   public bool IsEditMode => TblQMSChangeType.Id.HasValue;
    }
}