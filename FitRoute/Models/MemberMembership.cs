using FitRoute.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class MemberMembership
    {
        [Key]
        public int MemberMembershipId { get; set; }

        [Required]
        public int UserId { get; set; } // the Member
        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required]
        public int MembershipPlanId { get; set; }
        [ForeignKey("MembershipPlanId")]
        public MembershipPlan MembershipPlan { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

        public string PaymentStatus { get; set; }

        public string Feedback { get; set; }
        public int? Review { get; set; }

        public ICollection<FreezeRequest> FreezeRequests { get; set; }
    }
}