using System.ComponentModel.DataAnnotations;

namespace ZealEducationManager.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Course Name must be between 3 and 100 characters")]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; }

        [Required(ErrorMessage = "Fees is required")]
        [Range(1000, 500000, ErrorMessage = "Fees must be between PKR 1,000 and PKR 500,000")]
        [DataType(DataType.Currency)]
        [Display(Name = "Course Fees")]
        public decimal Fees { get; set; }

        [Required(ErrorMessage = "Duration is required")]
        [RegularExpression(@"^\d+\s+(month|months|year|years)$", ErrorMessage = "Duration must be like '3 months' or '1 year'")]
        [StringLength(20, ErrorMessage = "Duration cannot exceed 20 characters")]
        [Display(Name = "Course Duration")]
        public string Duration { get; set; }
    }
}