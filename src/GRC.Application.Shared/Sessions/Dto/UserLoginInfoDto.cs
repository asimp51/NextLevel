using Abp.Application.Services.Dto;

namespace GRC.Sessions.Dto
{
    public class UserLoginInfoDto : EntityDto<long>
    {
        public string Name { get; set; }

        public string Surname { get; set; }

        public string UserName { get; set; }
        public string EmailAddress { get; set; }
        public int? OrganizationUnitLogo { get; set; }

        public string ProfilePictureId { get; set; }
        public bool ActivateLogin { get; set; }
        public string DesignationTitle { get; set; }
        public string DisplayName { get; set; }

    }
}
