using System.ComponentModel.DataAnnotations;

namespace ZamZamAPI.Dtos.JobPost
{
    public class JobQualificationRequestDto
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Qualification description is required.")]
        [MaxLength(500, ErrorMessage = "Qualification description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 0;
    }
}
