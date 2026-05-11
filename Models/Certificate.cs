using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Certificate
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Candidate is required")]
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Certificate Name is required")]
        [StringLength(200, ErrorMessage = "Certificate Name cannot exceed 200 characters")]
        [Display(Name = "Certificate Name")]
        public string CertificateName { get; set; }

        [Required(ErrorMessage = "Issue Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Issue Date")]
        [CustomValidation(typeof(Certificate), nameof(ValidateIssueDate))]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [StringLength(50, ErrorMessage = "Certificate Number cannot exceed 50 characters")]
        [Display(Name = "Certificate Number")]
        public string CertificateNumber { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        // Navigation property
        [ForeignKey(nameof(CandidateId))]
        public Candidate? Candidate { get; set; }

        // Validation
        public static ValidationResult ValidateIssueDate(DateTime date, ValidationContext context)
        {
            if (date > DateTime.Now)
                return new ValidationResult("Issue Date cannot be in the future.");
            if (date.Year < 2020)
                return new ValidationResult("Issue Date year cannot be before 2020.");
            return ValidationResult.Success;
        }
    }
}