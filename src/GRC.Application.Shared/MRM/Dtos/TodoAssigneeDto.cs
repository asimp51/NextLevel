
using System;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;

namespace GRC.MRM.Dtos
{
    public class TodoAssigneeDto : EntityDto
    {

		 public int? TodolistId { get; set; }

		 		 public long? UserId { get; set; }
        public UserEditDto UserFk { get; set; }


    }
}