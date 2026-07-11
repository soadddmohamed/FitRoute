using FitRoute.Models;
using System.ComponentModel.DataAnnotations;

namespace FitRoute.Models
{
    // GLOBAL entity - NOT gym-scoped (shared across platform)
    public class SubscriptionPlan
    {
        [Key]
        public int SubscriptionPlanId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public int Duration { get; set; } // in days

        public decimal Price { get; set; }

        public int MaxMembers { get; set; }

        public int MaxStaff { get; set; }

        public ApprovalStatus Status { get; set; } = ApprovalStatus.Approved;

        public ICollection<GymSubscription> GymSubscriptions { get; set; }
    }
}


