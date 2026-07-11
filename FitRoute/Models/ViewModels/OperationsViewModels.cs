namespace FitRoute.Models.ViewModels
{
    public class AttendanceRowViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public int? AttendanceId { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public string Status { get; set; }
    }

    public class FreezeRequestViewModel
    {
        public int FreezeRequestId { get; set; }
        public int MemberMembershipId { get; set; }
        public string MemberName { get; set; }
        public string MembershipName { get; set; }
        public DateTime RequestDate { get; set; }
        public int Duration { get; set; }
        public ApprovalStatus Status { get; set; }
    }

    public class SubmitFreezeViewModel
    {
        public int MemberMembershipId { get; set; }
        public int Duration { get; set; }
    }

    public class TransactionCreateViewModel
    {
        public string Type { get; set; } // Income / Expense
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string Category { get; set; }
    }
}