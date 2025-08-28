using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCN.Dtos
{
    public class GetDifficultyTypeForEditOutput
    {
        public CreateOrEditDifficultyTypeDto DifficultyType { get; set; }

    }
}