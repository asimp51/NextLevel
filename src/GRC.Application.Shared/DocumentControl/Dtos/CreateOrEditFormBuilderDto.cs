using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditFormBuilderDto : EntityDto<int?>
    {

        public string FormName { get; set; }

        public string FormDescription { get; set; }

        public string JsonData { get; set; }

        public int? IsApproved { get; set; }
        public bool IsClone { get; set; }

        public virtual int? RecordGroupTypeId { get; set; }

        public long? OrganizationUnitId { get; set; }
		public virtual byte[] Bytes { get; set; }

		public virtual string ContentType { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual long? FileSize { get; set; }

	}

    public class UpdateFavorite : EntityDto<int?>
    {

        public bool Favorite { get; set; }

      

    }
    public class UpdateWeightage : EntityDto<int?>
    {

        public int? Weightage { get; set; }
        public decimal? WeightagePercentage { get; set; }



    }

}