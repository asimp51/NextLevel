using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GRC.WorkManagement.Dtos
{
   public class UserToProjectInput
    {
        [Range(1, long.MaxValue)]
        public long UserId { get; set; }

        [Range(1, int.MaxValue)]
        public int ProjectId { get; set; }
    }
}
