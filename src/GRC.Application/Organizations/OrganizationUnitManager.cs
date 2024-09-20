//using Abp.Authorization.Users;
//using GRC.Authorization.Users;
//using GRC.Sessions;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace GRC.Organizations
//{
//    public partial class OrganizationUnitManager
//    {
//        private readonly MyAppSession _myAppSession;
//        private readonly UserManager _userManager;

//        public OrganizationUnitManager(MyAppSession myAppSession, UserManager userManager)
//        {
//            _myAppSession = myAppSession;
//            _userManager = userManager;
//        }

//        public async Task SwitchOrganizationUnitAsync(UserOrganizationUnit newUserOrganizationUnit)
//        {
//            var oldOrganizationUnit = JsonSerializer.Deserialize<UserOrganizationUnit>(_myAppSession.OrganizationUnit);

//            _myAppSession.SetOrganizationUnit(newUserOrganizationUnit.OrganizationUnitId.ToString());

//            if (oldOrganizationUnit != null)
//            {
//                await _userManager.RemoveFromOrganizationUnitAsync(oldOrganizationUnit.UserId, oldOrganizationUnit.OrganizationUnitId);
//            }

//            await _userManager.AddToOrganizationUnitAsync(newUserOrganizationUnit.UserId, newUserOrganizationUnit.OrganizationUnitId);
//        }
//    }
//}
