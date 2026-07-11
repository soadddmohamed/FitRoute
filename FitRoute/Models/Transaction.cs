using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public int GymId { get; set; }
        [ForeignKey("GymId")]
        public Gym Gym { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } // Income / Expense

        public decimal Amount { get; set; }

        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        [MaxLength(100)]
        public string Category { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    }
}