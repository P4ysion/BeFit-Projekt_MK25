using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Display(Name = "Nazwa ćwiczenia")]
        [Required(ErrorMessage = "Proszę podać nazwę ćwiczenia.")]
        public string Name { get; set; }

        public ICollection<Exercise>? Exercises { get; set; }
    }
}