using GRC.QMS.Master.Audit.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblQMSAuditCriterias
{
    public class CreateOrEditTblQMSAuditCriteriaViewModel
    {
       public CreateOrEditTblQMSAuditCriteriaDto TblQMSAuditCriteria { get; set; }

	   		public string LTAuditTypeAuditTypeName { get; set;}


       public List<TblQMSAuditCriteriaLTAuditTypeLookupTableDto> TblQMSAuditCriteriaLTAuditTypeList { get; set;}


	   public bool IsEditMode => TblQMSAuditCriteria.Id.HasValue;
    }
}