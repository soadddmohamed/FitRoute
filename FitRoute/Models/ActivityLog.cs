using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class ActivityLog
    {
        [Key]
        public int LogId { get; set; }

        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        [MaxLength(100)]
        public string ActionType { get; set; }

        [MaxLength(150)]
        public string AffectedRecord { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}