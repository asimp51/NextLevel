using GRC.QMS.Master.Audit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSAuditTypes
{
    public class CreateOrEditTblQMSAuditTypeViewModel
    {
       public CreateOrEditTblQMSAuditTypeDto TblQMSAuditType { get; set; }

	   
       
	   public bool IsEditMode => TblQMSAuditType.Id.HasValue;
    }
}