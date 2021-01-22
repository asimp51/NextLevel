using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ISMS.Master.Dtos
{
    public class GetTblITIncidentSubCategoryForEditOutput
    {
		public CreateOrEditTblITIncidentSubCategoryDto TblITIncidentSubCategory { get; set; }

		public string TblITIncidentCategoryIncidentCategory { get; set;}


    }
}