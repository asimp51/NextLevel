
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class ObjectiveLevelDto : EntityDto
    {

        public  string LevelName { get; set; }
        public  bool IsStatic { get; set; }


    }
}