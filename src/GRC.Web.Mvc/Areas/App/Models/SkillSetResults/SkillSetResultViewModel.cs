using GRC.TrainingManagement.Dtos;

namespace GRC.Web.Areas.App.Models.SkillSetResults
{
    public class SkillSetResultViewModel : GetSkillSetResultForViewDto
    {
		public string FileName { get; set; }

		public string URL { get; set; }

		public string FileExtension { get; set; }
		public string ContentType { get; set; }
		public byte[] Bytes { get; set; }


	}
}