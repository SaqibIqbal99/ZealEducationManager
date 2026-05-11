using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Candidate
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^03[0-9]{9}$", ErrorMessage = "Phone must be a valid Pakistani number (03xxxxxxxxx)")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Course is required")]
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Batch is required")]
        [ForeignKey(nameof(Batch))]
        public int BatchId { get; set; }

        public Course? Course { get; set; }
        public Batch? Batch { get; set; }
    }
}