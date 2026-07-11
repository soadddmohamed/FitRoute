using FitRoute.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class GymSubscription
    {
        [Key]
        public int GymSubscriptionId { get; set; }

        [Required]
        public int GymId { get; set; }
        [ForeignKey("GymId")]
        public Gym Gym { get; set; }

        [Required]
        public int SubscriptionPlanId { get; set; }
        [ForeignKey("SubscriptionPlanId")]
        public SubscriptionPlan SubscriptionPlan { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

        public ICollection<GymPayment> GymPayments { get; set; }
    }
}