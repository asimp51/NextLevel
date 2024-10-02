
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class LegendKeyDto : EntityDto
    {
		public string Name { get; set; }

		public string Description { get; set; }

		public string Color { get; set; }

		public bool IsActive { get; set; }

		public int? Min { get; set; }

		public int? Max { get; set; }
        public virtual string MatrixValue { get; set; }
        public virtual string CellValue { get; set; }



    }
}