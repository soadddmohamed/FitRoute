using FitRoute.Models;
using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace FitRoute.Models
{
    public class Gym
    {
        [Key]
        public int GymId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        public string Address { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(150)]
        public string Email { get; set; }

        public GymStatus Status { get; set; } = GymStatus.PendingApproval;

        public bool SubscriptionStatus { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<User> Users { get; set; }
        public ICollection<GymSubscription> GymSubscriptions { get; set; }
        public ICollection<MembershipPlan> MembershipPlans { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}

