using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Material
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Candidate is required")]
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Material Name is required")]
        [StringLength(200, ErrorMessage = "Material Name cannot exceed 200 characters")]
        [Display(Name = "Material Name")]
        public string MaterialName { get; set; }

        [Required(ErrorMessage = "Issue Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Issue Date")]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; } = 1;

        [DataType(DataType.Currency)]
        [Display(Name = "Price (PKR)")]
        public decimal? Price { get; set; }

        [Display(Name = "Is Returned?")]
        public bool IsReturned { get; set; } = false;

        public DateTime? ReturnDate { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        // Navigation property
        [ForeignKey(nameof(CandidateId))]
        public Candidate? Candidate { get; set; }
    }
}