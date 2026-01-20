using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditVendorDto : EntityDto<int?>
    {

        public string SupplierName { get; set; }

        public string Services { get; set; }

        public string Location { get; set; }

        public int? IsCritical { get; set; }

        public string PrimaryAddress { get; set; }

        public string SecondaryAddress { get; set; }

        public string PrimaryContactPerson { get; set; }

        public string SecondaryContactPerson { get; set; }

        public string PrimaryPhone { get; set; }

        public string SecondaryPhone { get; set; }

        public string PrimaryEmail { get; set; }

        public string SecondaryEmail { get; set; }

        public string PrimaryResource { get; set; }

        public string BackupResource { get; set; }

        public string TaxId { get; set; }

        public int? VendorType { get; set; }

    }
}