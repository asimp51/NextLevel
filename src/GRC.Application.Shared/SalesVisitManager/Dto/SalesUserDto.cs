using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesUserDto : EntityDto
    {
        public long UserId { get; set; }

        public string UserName { get; set; }

        public string UserEmailAddress { get; set; }

        public int? SalesTeamId { get; set; }

        public string SalesTeamName { get; set; }

        [Required]
        public string Role { get; set; }

        public bool IsActive { get; set; }
    }
}