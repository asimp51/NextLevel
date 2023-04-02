using Abp.Application.Services.Dto;
using System;

namespace GRC.MOC.Dtos
{
    public class GetAllManagementOfChangesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? MaxChangeSourceFilter { get; set; }
        public int? MinChangeSourceFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public int? MaxIsRiskFilter { get; set; }
        public int? MinIsRiskFilter { get; set; }

        public int? MaxModuleIdFilter { get; set; }
        public int? MinModuleIdFilter { get; set; }

        public string ModuleNameFilter { get; set; }

        public int? MaxRecordIdFilter { get; set; }
        public int? MinRecordIdFilter { get; set; }

        public int? MaxIsApprovedFilter { get; set; }
        public int? MinIsApprovedFilter { get; set; }

        public string SignatureFilter { get; set; }

        public DateTime? MaxImplementationDateFilter { get; set; }
        public DateTime? MinImplementationDateFilter { get; set; }

        public string ImplementeeSignatureFilter { get; set; }

        public string MOCCodeFilter { get; set; }

        public string MitigationActionFilter { get; set; }

        public int? IsCustomerFilter { get; set; }

        public string CustomerEmailsFilter { get; set; }

        public int? IsDocumentModifiedFilter { get; set; }

        public int? IsPersonnelTrainedFilter { get; set; }

        public int? IsCustomerNotifiedFilter { get; set; }

        public string UserNameFilter { get; set; }

        public string UserName2Filter { get; set; }

        public string TypeOfChangeTitleFilter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

    }
}