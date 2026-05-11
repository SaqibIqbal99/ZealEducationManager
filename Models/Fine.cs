using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Fine
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Candidate is required")]
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Fine Amount is required")]
        [Range(1, 100000, ErrorMessage = "Fine Amount must be between PKR 1 and PKR 100,000")]
        [DataType(DataType.Currency)]
        [Display(Name = "Fine Amount (PKR)")]
        public decimal FineAmount { get; set; }

        [Required(ErrorMessage = "Fine Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Fine Date")]
        public DateTime FineDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Fine Reason is required")]
        [StringLength(200, ErrorMessage = "Fine Reason cannot exceed 200 characters")]
        [Display(Name = "Fine Reason")]
        public string FineReason { get; set; }

        [Range(0, 100, ErrorMessage = "Waiver percentage must be between 0 and 100")]
        [Display(Name = "Waiver (%)")]
        public decimal WaiverPercent { get; set; } = 0;

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        // Is fine paid or not?
        [Display(Name = "Is Paid?")]
        public bool IsPaid { get; set; } = false;

        public DateTime? PaidDate { get; set; }

        // Computed property (not stored)
        [NotMapped]
        [Display(Name = "Waiver Amount (PKR)")]
        public decimal WaiverAmount => (FineAmount * WaiverPercent) / 100;

        [NotMapped]
        [Display(Name = "Net Fine Amount (PKR)")]
        public decimal NetFineAmount => FineAmount - WaiverAmount;

        // Navigation property
        [ForeignKey(nameof(CandidateId))]
        public Candidate? Candidate { get; set; }
    }
}