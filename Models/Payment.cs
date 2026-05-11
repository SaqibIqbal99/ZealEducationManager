using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Candidate is required")]
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(1, 1000000, ErrorMessage = "Amount must be between PKR 1 and PKR 1,000,000")]
        [DataType(DataType.Currency)]
        [Display(Name = "Amount (PKR)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Payment Date")]
        [CustomValidation(typeof(Payment), nameof(ValidatePaymentDate))]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Payment Method is required")]
        [RegularExpression("^(Cash|Bank Transfer|Credit Card|Debit Card|Online|Cheque)$",
            ErrorMessage = "Payment Method must be Cash, Bank Transfer, Credit Card, Debit Card, Online, or Cheque")]
        [StringLength(50, ErrorMessage = "Payment Method cannot exceed 50 characters")]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        [Required(ErrorMessage = "Payment Type is required")]
        [RegularExpression("^(Admission Fee|Tuition Fee|Exam Fee|Late Fee|Library Fee|Other)$",
            ErrorMessage = "Payment Type must be Admission Fee, Tuition Fee, Exam Fee, Late Fee, Library Fee, or Other")]
        [StringLength(50, ErrorMessage = "Payment Type cannot exceed 50 characters")]
        [Display(Name = "Payment Type")]
        public string PaymentType { get; set; }

        [Range(0, 100, ErrorMessage = "Discount percentage must be between 0 and 100")]
        [Display(Name = "Discount (%)")]
        public decimal DiscountPercent { get; set; } = 0;

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        // Navigation property
        [ForeignKey(nameof(CandidateId))]
        public Candidate? Candidate { get; set; }

        // Computed properties (not stored in database)
        [NotMapped]
        [Display(Name = "Discount Amount (PKR)")]
        public decimal DiscountAmount => (Amount * DiscountPercent) / 100;

        [NotMapped]
        [Display(Name = "Net Paid Amount (PKR)")]
        public decimal NetPaidAmount => Amount - DiscountAmount;

        // Custom validation method for Payment Date
        public static ValidationResult ValidatePaymentDate(DateTime date, ValidationContext context)
        {
            if (date > DateTime.Now)
                return new ValidationResult("Payment Date cannot be in the future.");
            if (date < new DateTime(2020, 1, 1))
                return new ValidationResult("Payment Date cannot be before year 2020.");
            return ValidationResult.Success;
        }
    }
}