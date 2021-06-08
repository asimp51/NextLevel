using GRC.LookUps.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.Authorization.Users;

namespace GRC.Web.Areas.App.Models.TblTeams
{
    public class CreateOrEditTblTeamModalViewModel
    {
       public CreateOrEditTblTeamDto TblTeam { get; set; }

        public List<long> MemberedTeam { get; set; }
        public List<User> User { get; set; }

        public bool IsEditMode => TblTeam.Id.HasValue;
    }
}