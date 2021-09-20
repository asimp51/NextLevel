using GRC.QMS.Master.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSDocumentCategories
{
    public class CreateOrEditTblQMSDocumentCategoryModalViewModel
    {
       public CreateOrEditTblQMSDocumentCategoryDto TblQMSDocumentCategory { get; set; }

	   
       
	   public bool IsEditMode => TblQMSDocumentCategory.Id.HasValue;
    }
}