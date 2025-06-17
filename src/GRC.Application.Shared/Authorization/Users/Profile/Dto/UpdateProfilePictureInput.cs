using System;
using System.ComponentModel.DataAnnotations;
using Abp.Extensions;
using Abp.Runtime.Validation;

namespace GRC.Authorization.Users.Profile.Dto
{
    public class UpdateProfilePictureInput : ICustomValidate
    {
        [MaxLength(400)]
        public string FileToken { get; set; }

        public string ContentType { get; set; }
        public string FileType { get; set; }
        public string FileName { get; set; }
        public string FileExtention { get; set; }


        public int X { get; set; }

        public int Y { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public long? UserId { get; set; }
        public long? OrganizationUnitId { get; set; }
        public int? Id { get; set; }


        public bool UseGravatarProfilePicture { get; set; }
        public void AddValidationErrors(CustomValidationContext context)
        {
            if (!UseGravatarProfilePicture && FileToken.IsNullOrEmpty())
            {
                throw new ArgumentNullException(nameof(FileToken));
            }
        }
    }
}