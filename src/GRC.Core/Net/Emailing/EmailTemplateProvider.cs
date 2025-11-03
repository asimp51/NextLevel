using System;
using System.Collections.Concurrent;
using System.Text;
using Abp.Dependency;
using Abp.Extensions;
using Abp.IO.Extensions;
using Abp.Reflection.Extensions;
using GRC.Url;

namespace GRC.Net.Emailing
{
    public class EmailTemplateProvider : IEmailTemplateProvider, ISingletonDependency
    {
        private readonly IWebUrlService _webUrlService;
        private readonly ConcurrentDictionary<string, string> _defaultTemplates;

        public EmailTemplateProvider(IWebUrlService webUrlService)
        {
            _webUrlService = webUrlService;
            _defaultTemplates = new ConcurrentDictionary<string, string>();
        }

        public string GetDefaultTemplate(int? tenantId)
        {
            var tenancyKey = tenantId.HasValue ? tenantId.Value.ToString() : "host";

            return _defaultTemplates.GetOrAdd(tenancyKey, key =>
            {
                using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.default.html"))
                {
                    var bytes = stream.GetAllBytes();
                    var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                    template = template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                    return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl(tenantId));
                }
            });
        }

        public string NotificationTemplate(int? type , int? tenantId)
        {
            var tenancyKey = tenantId.HasValue ? tenantId.Value.ToString() : "host";
            if (type == 1)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.BASISSTYLE.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        template = template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl(tenantId));
                    }
                });
            }
            else if (type == 2)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.DocumentNotification.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        template = template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl(tenantId));
                    }
                });
            }
            else if (type == 3)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.DocumentApproval.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        template = template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl(tenantId));
                    }
                });
            }
            else if (type == 4)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.CORRECTIVEACTION.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        return template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                       // return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl(tenantId));
                    }
                });
            }
            else if (type == 5)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.OverDueTask.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        return template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                      //  return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl1(tenantId));
                    }
                });
            }
            else if (type == 6)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.OverDueAudit.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        return template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        //  return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl1(tenantId));
                    }
                });
            }
            else if (type == 7)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.OverDueRisk.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        return template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        //  return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl1(tenantId));
                    }
                });
            }
            else if (type == 8)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.TanentSubscription.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        return template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        //  return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl1(tenantId));
                    }
                });
            }
            else if (type == 9)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.InitialIncident.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        return template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        //  return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl1(tenantId));
                    }
                });
            }
            else if (type == 10)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.DocumentNotificationReview.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        return template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        //  return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl1(tenantId));
                    }
                });
            }
            else if (type == 11)
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.Objective.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        return template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        //  return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl1(tenantId));
                    }
                });
            }
            else 
            {
                return _defaultTemplates.GetOrAdd(tenancyKey, key =>
                {
                    using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.DocumentRejection.html"))
                    {
                        var bytes = stream.GetAllBytes();
                        var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                        template = template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                        return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl(tenantId));
                    }
                });
            }
        }

        public string GetAgendaTemplate(int? tenantId)
        {
            var tenancyKey = tenantId.HasValue ? tenantId.Value.ToString() : "host";

            return _defaultTemplates.GetOrAdd(tenancyKey, key =>
            {
                using (var stream = typeof(EmailTemplateProvider).GetAssembly().GetManifestResourceStream("GRC.Net.Emailing.EmailTemplates.MeetingAgenda.html"))
                {
                    var bytes = stream.GetAllBytes();
                    var template = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
                    // template = template.Replace("{THIS_YEAR}", DateTime.Now.Year.ToString());
                    // return template.Replace("{EMAIL_LOGO_URL}", GetTenantLogoUrl(tenantId));
                    return template;
                }
            });
        }


        private string GetTenantLogoUrl(int? tenantId)
        {
            if (!tenantId.HasValue)
            {
                return _webUrlService.GetServerRootAddress().EnsureEndsWith('/') + "TenantCustomization/GetTenantLogo?skin=light";
            }

            return _webUrlService.GetServerRootAddress().EnsureEndsWith('/') + "TenantCustomization/GetTenantLogo?skin=light&tenantId=" + tenantId.Value;
        }
        private string GetTenantLogoUrl1(int? tenantId)
        {
            if (!tenantId.HasValue)
            {
                return _webUrlService.GetServerRootAddress().EnsureEndsWith('/') + "TenantCustomization/GetTenantLogo?skin=light";
            }

            return _webUrlService.GetServerRootAddress().EnsureEndsWith('/') + "TenantCustomization/GetLogo?tenantId=" + tenantId.Value;
        }
    }
}