using GRC.DocumentControl.Dtos;

using Abp.Extensions;
using GleamTech.FileUltimate.AspNet.UI;

namespace GRC.Web.Areas.App.Models.DocumentManagements
{
    public class CreateOrEditDocumentManagementViewModel
    {
       public CreateOrEditDocumentManagementDto DocumentManagement { get; set; }
        public FileManager FileManager { get; set; }



        public bool IsEditMode => DocumentManagement.Id.HasValue;
    }
}