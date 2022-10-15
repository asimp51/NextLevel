using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GRC.WorkManagement.Dtos
{
    public class MoveProjectInput
    {
        [Range(1, long.MaxValue)]
        public int Id { get; set; }

        public int? NewParentId { get; set; }
    }
}
