using System.ComponentModel.DataAnnotations;

namespace ZealEducationManager.Models
{
    public class Batch
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Batch Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Batch Name must be between 3 and 100 characters")]
        public string BatchName { get; set; }

        [Required(ErrorMessage = "Timing is required")]
        [RegularExpression(@"^(morning|evening|night)$", ErrorMessage = "Timing must be morning, evening, or night")]
        public string Timing { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public int CourseId { get; set; }

        // Navigation property
        public Course? Course { get; set; }
    }
}