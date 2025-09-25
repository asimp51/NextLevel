using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBCPlanDto : EntityDto<int?>
    {

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public string Scope { get; set; }

        public string Objective { get; set; }

        public string Responsibilities { get; set; }

        public string Criteria { get; set; }

        public string DisruptionJson { get; set; }

        public string CommunicationJson { get; set; }

        public string LinkedProcess { get; set; }

        public string RecoveryStrategies { get; set; }

        public string RecoveryStrategyDetail { get; set; }

        public string Teams { get; set; }

        public string FilePath { get; set; }

        public string FileExtension { get; set; }

        public string FileName { get; set; }

        public int? FileSize { get; set; }

        public bool IsAttachment { get; set; }

        public int? TblTeamId { get; set; }

        public int? BCRevoveryStrategyId { get; set; }

        public int? BIProcessId { get; set; }

        public string BIProcessIds { get; set; }

        public string DependencyJson { get; set; }

        public string TeamsIds { get; set; }

        public long? UserId { get; set; }

        public string BCPRoleIds { get; set; }

        public string BackUBCPRoleIds { get; set; }

        public string VendorsIds { get; set; }

        public string DynamicJson { get; set; }

    }
}