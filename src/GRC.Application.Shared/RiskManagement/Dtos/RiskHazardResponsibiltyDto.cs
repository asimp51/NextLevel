
using System;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskHazardResponsibiltyDto : EntityDto
    {

		 public int? RiskHazardId { get; set; }

		 		 public long? UserId { get; set; }

        public UserEditDto UserFk { get; set; }

    }
}