using Abp.Application.Services.Dto;
using System;

namespace GRC.Common.Dtos
{
    public class GetAllRecordPermissionsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? MaxRecordIdFilter { get; set; }
        public int? MinRecordIdFilter { get; set; }

        public int? MaxModuleIdFilter { get; set; }
        public int? MinModuleIdFilter { get; set; }

        public int? ViewFilter { get; set; }

        public int? EditFilter { get; set; }

        public int? CreateFilter { get; set; }

        public int? DeleteFilter { get; set; }

        public string NotifiedUsersFilter { get; set; }

        public int? FilledFilter { get; set; }

        public int? EditedFilter { get; set; }

        public string UserNameFilter { get; set; }

    }
}