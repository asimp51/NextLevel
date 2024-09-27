//using Abp.Authorization.Users;
//using Abp.Configuration.Startup;
//using Abp.Dependency;
//using Abp.MultiTenancy;
//using Abp.Runtime.Session;
//using Abp.Runtime;
//using System;
//using System.Collections.Generic;
//using System.Security.Claims;
//using System.Text;
//using GRC.Authorization.Users;
//using System.Threading.Tasks;
//using System.Text.Json;
//using System.Linq;

//namespace GRC.Sessions
//{
//    public class MyAppSession : ClaimsAbpSession, ITransientDependency
//    {
//        private const string OrganizationUnitClaimTypeName = "Application_OrganizationUnit";
//        private const string OrganizationUnitClaimTypeName = "Application_OrganizationUnits";

//        private readonly UserManager _userManager;
//        public MyAppSession(
//            IPrincipalAccessor principalAccessor,
//            IMultiTenancyConfig multiTenancy,
//            ITenantResolver tenantResolver,
//            IAmbientScopeProvider<SessionOverride> sessionOverrideScopeProvider,
//        UserManager userManager) :
//            base(principalAccessor, multiTenancy, tenantResolver, sessionOverrideScopeProvider)
//        {
//            _userManager = userManager;
//        }

//        public string OrganizationUnit => PrincipalAccessor.Principal?.Claims.FirstOrDefault(c => c.Type == OrganizationUnitClaimTypeName)?.Value;

//        public async Task SwitchOrganizationUnitAsync(UserOrganizationUnit newUserOrganizationUnit)
//        {
//            var oldOrganizationUnit = JsonSerializer.Deserialize<UserOrganizationUnit>(OrganizationUnit);

//            SetOrganizationUnit(newUserOrganizationUnit.OrganizationUnitId.ToString());

//            await _userManager.RemoveFromOrganizationUnitAsync(oldOrganizationUnit.UserId, oldOrganizationUnit.OrganizationUnitId);
//        }

//        public void SetOrganizationUnit(string newOrganizationUnit)
//        {
//            var identity = PrincipalAccessor.Principal?.Identity as ClaimsIdentity;
//            if (identity != null)
//            {
//                var oldOrganizationUnitClaim = identity.FindFirst(OrganizationUnitClaimTypeName);
//                if (oldOrganizationUnitClaim != null)
//                {
//                    identity.RemoveClaim(oldOrganizationUnitClaim);
//                }

//                identity.AddClaim(new Claim(OrganizationUnitClaimTypeName, newOrganizationUnit));
//            }
//        }
//    }

//    public class OrganizationUnitManager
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
