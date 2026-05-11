using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Candidate is required")]
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Attendance Date")]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(Present|Absent|Late|Half Day)$",
            ErrorMessage = "Status must be Present, Absent, Late, or Half Day")]
        [Display(Name = "Attendance Status")]
        public string Status { get; set; } = "Present";

        [Range(0, 12, ErrorMessage = "Hours must be between 0 and 12")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; } = 0;

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        // Navigation property
        [ForeignKey(nameof(CandidateId))]
        public Candidate? Candidate { get; set; }
    }
}