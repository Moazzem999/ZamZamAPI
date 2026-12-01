using System.ComponentModel.DataAnnotations;

namespace ZamZamAPI.Dtos.JobPost
{
    public class JobResponsibilityRequestDto
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Responsibility description is required.")]
        [MaxLength(500, ErrorMessage = "Responsibility description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 0;
    }
}
