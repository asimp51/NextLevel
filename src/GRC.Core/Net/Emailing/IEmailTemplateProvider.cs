namespace GRC.Net.Emailing
{
    public interface IEmailTemplateProvider
    {
        string GetDefaultTemplate(int? tenantId);
        string GetAgendaTemplate(int? tenantId);

    }
}
