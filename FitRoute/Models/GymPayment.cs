using FitRoute.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class GymPayment
    {
        [Key]
        public int GymPaymentId { get; set; }

        [Required]
        public int GymSubscriptionId { get; set; }
        [ForeignKey("GymSubscriptionId")]
        public GymSubscription GymSubscription { get; set; }

        public decimal Amount { get; set; }

        [MaxLength(300)]
        public string Receipt { get; set; } // file path / URL

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    }
}
