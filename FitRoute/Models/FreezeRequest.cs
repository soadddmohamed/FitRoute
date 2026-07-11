using FitRoute.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class FreezeRequest
    {
        [Key]
        public int FreezeRequestId { get; set; }

        [Required]
        public int MemberMembershipId { get; set; }
        [ForeignKey("MemberMembershipId")]
        public MemberMembership MemberMembership { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public int Duration { get; set; } // days

        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    }
}