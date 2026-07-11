using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        [MaxLength(150)]
        public string Title { get; set; }

        public string Message { get; set; }

        public bool Status { get; set; } = false; // read/unread

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}