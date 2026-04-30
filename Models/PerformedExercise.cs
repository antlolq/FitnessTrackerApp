using System.ComponentModel.DataAnnotations;

namespace FitnessTrackerApp.Models
{
    public class PerformedExercise
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Wybór ćwiczenia jest wymagany.")]
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }
        
        public ExerciseType ExerciseType { get; set; }

        [Required]
        public int TrainingSessionId { get; set; }
        
        public TrainingSession TrainingSession { get; set; }

        [Required(ErrorMessage = "Pole {0} jest wymagane.")]
        [Range(0.0, 500.0, ErrorMessage = "{0} musi wynosić od {1} do {2}.")]
        [Display(Name = "Obciążenie [kg]")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Pole {0} jest wymagane.")]
        [Range(1, 100, ErrorMessage = "{0} musi wynosić od {1} do {2}.")]
        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Required(ErrorMessage = "Pole {0} jest wymagane.")]
        [Range(1, 1000, ErrorMessage = "{0} musi wynosić od {1} do {2}.")]
        [Display(Name = "Liczba powtórzeń w serii")]
        public int Reps { get; set; }
    }
}