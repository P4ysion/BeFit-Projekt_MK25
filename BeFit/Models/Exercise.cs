using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Display(Name = "Obciążenie (kg)")]
        public double Load { get; set; }

        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Display(Name = "Powtórzenia")]
        public int Reps { get; set; }

        [Display(Name = "Sesja")]
        public int SessionId { get; set; }
        public Session? Session { get; set; }

        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }
        public ExerciseType? ExerciseType { get; set; }
    }
}