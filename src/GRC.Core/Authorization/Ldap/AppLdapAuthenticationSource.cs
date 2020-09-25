using Abp.Zero.Ldap.Authentication;
using Abp.Zero.Ldap.Configuration;
using GRC.Authorization.Users;
using GRC.MultiTenancy;

namespace GRC.Authorization.Ldap
{
    public class AppLdapAuthenticationSource : LdapAuthenticationSource<Tenant, User>
    {
        public AppLdapAuthenticationSource(ILdapSettings settings, IAbpZeroLdapModuleConfig ldapModuleConfig)
            : base(settings, ldapModuleConfig)
        {
        }
    }
}