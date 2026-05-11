using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class ExamResult
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Exam is required")]
        public int ExamId { get; set; }

        [Required(ErrorMessage = "Candidate is required")]
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Obtained Marks is required")]
        [Range(0, 100, ErrorMessage = "Obtained Marks must be between 0 and 100")]
        [Display(Name = "Obtained Marks")]
        public decimal ObtainedMarks { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        public DateTime ResultDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey(nameof(ExamId))]
        public Exam? Exam { get; set; }

        [ForeignKey(nameof(CandidateId))]
        public Candidate? Candidate { get; set; }

        // Computed property (not stored)
        [NotMapped]
        [Display(Name = "Percentage")]
        public decimal Percentage => Exam != null && Exam.TotalMarks > 0
            ? (ObtainedMarks / Exam.TotalMarks) * 100
            : 0;

        [NotMapped]
        [Display(Name = "Status")]
        public string Status => Exam != null
            ? (ObtainedMarks >= Exam.PassingMarks ? "Pass" : "Fail")
            : "N/A";
    }
}