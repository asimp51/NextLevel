using System.ComponentModel.DataAnnotations;

namespace GRC.Authorization.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}
