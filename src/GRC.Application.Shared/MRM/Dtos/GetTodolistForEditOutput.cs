using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetTodolistForEditOutput
    {
		public CreateOrEditTodolistDto Todolist { get; set; }

		public string UserName { get; set;}


    }
}