using System.ComponentModel.DataAnnotations;

namespace FitRoute.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required, Display(Name = "Username or Email")]
        public string Username { get; set; }

        [Required, MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class RegisterTraineeViewModel
    {
        // ---- Step 1: Personal info ----
        [Required, Display(Name = "Full name")]
        public string FullName { get; set; }

        [Required, DataType(DataType.Date), Display(Name = "Date of birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public string Location { get; set; }

        [Required, Phone]
        public string Phone { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        // ---- Step 2: Health / Fitness info ----
        [Required, Range(30, 300), Display(Name = "Weight (kg)")]
        public double WeightKg { get; set; }

        [Required, Range(100, 250), Display(Name = "Height (cm)")]
        public double HeightCm { get; set; }

        [Required, Display(Name = "Fitness Goal")]
        public string Goal { get; set; }

        [Display(Name = "Any Medical Conditions")]
        public string MedicalConditions { get; set; }

        [Required, MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class RegisterProViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6), DataType(DataType.Password)]
        public string Password { get; set; }

        // "Gym" or "Coach"
        [Required]
        public string Role { get; set; }
    }
}