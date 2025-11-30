using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Session : IValidatableObject
    {
        public int Id { get; set; }

        [Display(Name = "Data rozpoczęcia")]
        [Required]
        public DateTime StartDate { get; set; }

        [Display(Name = "Data zakończenia")]
        [Required]
        public DateTime EndDate { get; set; }

        public string? UserId { get; set; }
        public IdentityUser? User { get; set; }

        public ICollection<Exercise>? Exercises { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate < StartDate)
                yield return new ValidationResult("Koniec nie może być przed początkiem.", new[] { nameof(EndDate) });
        }
    }
}