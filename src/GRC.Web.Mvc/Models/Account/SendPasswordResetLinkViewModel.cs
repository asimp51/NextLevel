using System.ComponentModel.DataAnnotations;

namespace GRC.Web.Models.Account
{
    public class SendPasswordResetLinkViewModel
    {
        [Required]
        public string EmailAddress { get; set; }
    }
}