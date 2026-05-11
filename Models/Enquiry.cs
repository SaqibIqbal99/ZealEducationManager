using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Enquiry
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^03[0-9]{9}$", ErrorMessage = "Phone must be a valid Pakistani number (03xxxxxxxxx)")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public int CourseId { get; set; }

        [StringLength(500, ErrorMessage = "Message cannot exceed 500 characters")]
        public string Message { get; set; }

        public DateTime EnquiryDate { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey(nameof(CourseId))]
        public Course? Course { get; set; }
    }
}