using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetTodoAssigneeForEditOutput
    {
		public CreateOrEditTodoAssigneeDto TodoAssignee { get; set; }

		public string TodolistTitle { get; set;}

		public string UserName { get; set;}


    }
}