using System.ComponentModel.DataAnnotations;

namespace academy.Models
{
    public class Cancidate
    {
        [Required(ErrorMessage = "E-mail is valid")]
        public String? Email { get; set; } = String.Empty;

        [Required(ErrorMessage = "First Name is valid")]
        public String? FirstName { get; set; } = String.Empty;

        [Required(ErrorMessage ="Last Name is valid")]
        public String? LastName { get; set; } = String.Empty;

        public String? FullName => $"{FirstName} {LastName?.ToUpper()}";
        public int? Age { get; set; }
        [Required(ErrorMessage ="Selected Course is valid")]
        public String? SelectedCourse { get; set; } = String.Empty;
        public DateTime ApplyAt { get; set; }

        public Cancidate()
        {
            ApplyAt = DateTime.Now;
        }
    }
}