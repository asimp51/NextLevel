using GRC.QMS.Master.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSDisposalMethods
{
    public class CreateOrEditTblQMSDisposalMethodViewModel
    {
       public CreateOrEditTblQMSDisposalMethodDto TblQMSDisposalMethod { get; set; }

	   
       
	   public bool IsEditMode => TblQMSDisposalMethod.Id.HasValue;
    }
}