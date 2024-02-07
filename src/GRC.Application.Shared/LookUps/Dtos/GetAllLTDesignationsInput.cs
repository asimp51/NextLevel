using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllLTDesignationsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DesignationTitleFilter { get; set; }

		public int? MaxParentIdFilter { get; set; }
		public int? MinParentIdFilter { get; set; }



    }


    public class GetAllDepartmentInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
        public string TitleFilter { get; set; }


        public int? MaxParentIdFilter { get; set; }
        public int? MinParentIdFilter { get; set; }



    }

}