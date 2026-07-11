namespace FitRoute.Models.ViewModels
{
    public class PendingGymViewModel
    {
        public int GymId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedDate { get; set; }
        public GymStatus Status { get; set; }
    }

    public class PendingGymPaymentViewModel
    {
        public int GymPaymentId { get; set; }
        public int GymSubscriptionId { get; set; }
        public string GymName { get; set; }
        public string PlanName { get; set; }
        public decimal Amount { get; set; }
        public string Receipt { get; set; }
        public DateTime PaymentDate { get; set; }
        public ApprovalStatus Status { get; set; }
    }
}