using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        [Required]
        public int MemberId { get; set; }
        [ForeignKey("MemberId")]
        public User Member { get; set; }

        [Required]
        public int ReceptionistId { get; set; }
        [ForeignKey("ReceptionistId")]
        public User Receptionist { get; set; }

        public DateTime CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        [MaxLength(50)]
        public string Method { get; set; } = "Manual";

        public string Status { get; set; }
    }
}