using FitRoute.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class MembershipPlan
    {
        [Key]
        public int MembershipPlanId { get; set; }

        [Required]
        public int GymId { get; set; }
        [ForeignKey("GymId")]
        public Gym Gym { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public int Duration { get; set; } // days

        public decimal Price { get; set; }

        public ApprovalStatus Status { get; set; } = ApprovalStatus.Approved;

        public ICollection<MemberMembership> MemberMemberships { get; set; }
    }
}
