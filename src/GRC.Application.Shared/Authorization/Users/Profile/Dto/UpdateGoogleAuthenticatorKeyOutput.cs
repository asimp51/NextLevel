using System.Collections.Generic;

namespace GRC.Authorization.Users.Profile.Dto
{
    public class UpdateGoogleAuthenticatorKeyOutput
    {
        public string QrCodeSetupImageUrl { get; set; }
        public IEnumerable<string> RecoveryCodes { get; set; }

    }
}
