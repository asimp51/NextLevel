using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectFileWorkflowViewDto:AuditedEntityDto
    {
        public string Comment { get; set; }

        public int? Status { get; set; }


        public long? UserId { get; set; }

        public int? ProjectFileId { get; set; }

        public UserListDto UserFk { get; set; }
        public byte[] Bytes { get; set; }

        public string ContentType { get; set; }

        public string FileExtension { get; set; }

        public string FileName { get; set; }

        public long? FileSize { get; set; }
        public bool ActivateFlow { get; set; }
        public int? FlowType { get; set; }
        public int? TenantId { get; set; }
        public string AutoCode { get; set; }
    }
}
