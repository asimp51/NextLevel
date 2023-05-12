
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using GRC.Sessions.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentManagementDto : AuditedEntityDto<int?>
    {

		public string DocumentName { get; set; }
		public IFormFile MyFile { get; set; }
		public  string FileExtension { get; set; }

		public  string FileName { get; set; }

		public  int? FileSize { get; set; }
		public virtual string DocumentCode { get; set; }
        public virtual string DocumentNo { get; set; }

        public virtual string DocumentVersion { get; set; }
		public virtual string Statement { get; set; }

		public string DocumentFreeStyle { get; set; }

		public virtual DateTime? ApprovalDate { get; set; }

		public string FilePath { get; set; }
		
		
		public string RecordLocation { get; set; }


		public virtual DateTime? Retention { get; set; }

		public virtual int? MediaTypeId { get; set; }


		public DateTime? EffectiveDate { get; set; }

		public DateTime? NextReviewDate { get; set; }

		public int DocumentTemplateType { get; set; }
		public virtual string Purpose { get; set; }
		public virtual string AssociatedRecord { get; set; }

		public virtual string Scope { get; set; }
		public virtual string ProcessOwner { get; set; }

		public string FolderPath { get; set; }
		
		
		 public int? DisposalMethodId { get; set; }
		 
		 		 public int? DocumentTypeId { get; set; }
		public string DocumentTypeName { get; set; }

		public int? DocumentCategoryId { get; set; }
		public string DocumentCategoryName { get; set; }

		public long? OrganizationUnitId { get; set; }
		public string DepartmentName { get; set; }

		public long? Author { get; set; }
		public string AuthorName { get; set; }

		public long? Approver { get; set; }
		public string ApproverName { get; set; }
		public  bool? IsApproved { get; set; }

		public List<long> MemberedReviewer { get; set; }
		public string[] ReviewRights { get; set; }
		public string[] viewRights { get; set; }
		public string ProcessList { get; set; }

		public string[] ViewAndChangeRights { get; set; }

		public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

		public string GetLogoUrl(string appPath, string logoSkin)
		{
			if (LoginInformations?.Tenant?.LogoId == null)
			{
				return appPath + $"Common/Images/thinkproxlogo.png";
			}

			//id parameter is used to prevent caching only.
			return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
		}
		public List<long> MemberedViewer { get; set; }

		public List<long> MemberedEditor { get; set; }
		public List<DocumentProcessDto> DocumentProcess { get; set; }


	}
}