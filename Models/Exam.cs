using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Exam
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Exam Title is required")]
        [StringLength(100, ErrorMessage = "Exam Title cannot exceed 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Exam Date is required")]
        [DataType(DataType.Date)]
        public DateTime ExamDate { get; set; }

        [Required(ErrorMessage = "Start Time is required")]
        [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End Time is required")]
        [DataType(DataType.Time)]
        public TimeSpan EndTime { get; set; }

        [Range(0, 100, ErrorMessage = "Total Marks must be between 0 and 100")]
        public int TotalMarks { get; set; }

        [Range(0, 100, ErrorMessage = "Passing Marks must be between 0 and 100")]
        public int PassingMarks { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        // Navigation property
        [ForeignKey(nameof(CourseId))]
        public Course? Course { get; set; }
    }
}