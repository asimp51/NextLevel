using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllTodoAssigneesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }


		 public string TodolistTitleFilter { get; set; }

		 		 public string UserNameFilter { get; set; }

		 
    }
}