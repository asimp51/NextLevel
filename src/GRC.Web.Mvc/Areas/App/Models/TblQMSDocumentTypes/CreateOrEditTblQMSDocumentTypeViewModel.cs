using GRC.QMS.Master.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSDocumentTypes
{
    public class CreateOrEditTblQMSDocumentTypeModalViewModel
    {
       public CreateOrEditTblQMSDocumentTypeDto TblQMSDocumentType { get; set; }

	   
       
	   public bool IsEditMode => TblQMSDocumentType.Id.HasValue;
    }
}