using GRC.QMS.Master.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSMediaTypes
{
    public class CreateOrEditTblQMSMediaTypeViewModel
    {
       public CreateOrEditTblQMSMediaTypeDto TblQMSMediaType { get; set; }

	   
       
	   public bool IsEditMode => TblQMSMediaType.Id.HasValue;
    }
}