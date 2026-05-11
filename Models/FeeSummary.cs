namespace ZealEducationManager.Models
{
    public class FeeSummary
    {
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CourseName { get; set; }
        public string BatchName { get; set; }
        public decimal TotalFees { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalDiscountGiven { get; set; }
        public decimal Outstanding { get; set; }

        // Additional helpful properties
        public decimal PaidPercentage => TotalFees > 0 ? (TotalPaid / TotalFees) * 100 : 0;
        public string PaymentStatus => Outstanding <= 0 ? "Paid" : (TotalPaid > 0 ? "Partial" : "Unpaid");
    }
}