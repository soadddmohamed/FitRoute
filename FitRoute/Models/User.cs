using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitRoute.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public int? GymId { get; set; }
        [ForeignKey("GymId")]
        public Gym Gym { get; set; }

        public RoleType Role { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; }

        [Required, MaxLength(150)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        public UserStatus Status { get; set; } = UserStatus.Active;

        public int? TrainerId { get; set; }
        [ForeignKey("TrainerId")]
        public User Trainer { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

        // ---- Trainee (Member) signup fields ----
        public DateTime? DateOfBirth { get; set; }
        [MaxLength(20)]
        public string Gender { get; set; }
        [MaxLength(150)]
        public string Location { get; set; }
        public double? HeightCm { get; set; }
        public double? WeightKg { get; set; }
        [MaxLength(100)]
        public string Goal { get; set; }
        [MaxLength(500)]
        public string MedicalConditions { get; set; }

        // Navigation
        public ICollection<User> AssignedMembers { get; set; }
        public ICollection<MemberMembership> MemberMemberships { get; set; }
        public ICollection<Attendance> AttendancesAsMember { get; set; }
        public ICollection<Attendance> AttendancesRecordedByReceptionist { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        public ICollection<ActivityLog> ActivityLogs { get; set; }
    }
}