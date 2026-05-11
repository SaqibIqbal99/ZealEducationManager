using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZealEducationManager.Models
{
    public class Installment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Candidate is required")]
        public int CandidateId { get; set; }

        [Required(ErrorMessage = "Total Amount is required")]
        [Range(1, 1000000, ErrorMessage = "Total Amount must be between PKR 1 and PKR 1,000,000")]
        [DataType(DataType.Currency)]
        [Display(Name = "Total Amount (PKR)")]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Number of Installments is required")]
        [Range(1, 24, ErrorMessage = "Number of Installments must be between 1 and 24")]
        [Display(Name = "Number of Installments")]
        public int NumberOfInstallments { get; set; }

        [Required(ErrorMessage = "Installment Amount is required")]
        [Range(1, 1000000, ErrorMessage = "Installment Amount must be between PKR 1 and PKR 1,000,000")]
        [DataType(DataType.Currency)]
        [Display(Name = "Installment Amount (PKR)")]
        public decimal InstallmentAmount { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        [CustomValidation(typeof(Installment), nameof(ValidateStartDate))]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "End Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        [CustomValidation(typeof(Installment), nameof(ValidateEndDate))]
        public DateTime EndDate { get; set; }

        [Display(Name = "Next Due Date")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Installment), nameof(ValidateNextDueDate))]
        public DateTime? NextDueDate { get; set; }

        [Display(Name = "Paid Installments")]
        [Range(0, 24, ErrorMessage = "Paid Installments must be between 0 and 24")]
        public int PaidInstallments { get; set; } = 0;

        [Display(Name = "Remaining Installments")]
        public int RemainingInstallments => NumberOfInstallments - PaidInstallments;

        [Display(Name = "Total Paid Amount (PKR)")]
        public decimal TotalPaidAmount => PaidInstallments * InstallmentAmount;

        [Display(Name = "Remaining Amount (PKR)")]
        public decimal RemainingAmount => TotalAmount - TotalPaidAmount;

        [Display(Name = "Is Completed?")]
        public bool IsCompleted => RemainingInstallments <= 0;

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

        // Navigation property
        [ForeignKey(nameof(CandidateId))]
        public Candidate? Candidate { get; set; }

        // Custom Validation Methods

        // Start Date validation
        public static ValidationResult ValidateStartDate(DateTime date, ValidationContext context)
        {
            if (date > DateTime.Now)
                return new ValidationResult("Start Date cannot be in the future.");
            if (date.Year < 2020)
                return new ValidationResult("Start Date year cannot be before 2020.");
            if (date.Year > 2030)
                return new ValidationResult("Start Date year cannot be beyond 2030.");
            return ValidationResult.Success;
        }

        // End Date validation
        public static ValidationResult ValidateEndDate(DateTime date, ValidationContext context)
        {
            var instance = (Installment)context.ObjectInstance;
            if (date < instance.StartDate)
                return new ValidationResult("End Date must be greater than Start Date.");
            if (date.Year < 2020)
                return new ValidationResult("End Date year cannot be before 2020.");
            if (date.Year > 2030)
                return new ValidationResult("End Date year cannot be beyond 2030.");
            return ValidationResult.Success;
        }

        // Next Due Date validation
        public static ValidationResult ValidateNextDueDate(DateTime? date, ValidationContext context)
        {
            if (date.HasValue)
            {
                var instance = (Installment)context.ObjectInstance;
                if (date.Value < instance.StartDate)
                    return new ValidationResult("Next Due Date must be greater than Start Date.");
                if (date.Value.Year < 2020)
                    return new ValidationResult("Next Due Date year cannot be before 2020.");
                if (date.Value.Year > 2030)
                    return new ValidationResult("Next Due Date year cannot be beyond 2030.");
            }
            return ValidationResult.Success;
        }
    }
}