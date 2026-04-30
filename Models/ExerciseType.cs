using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitnessTrackerApp.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Pole {0} jest wymagane.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} musi mieć od {2} do {1} znaków.")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; }

        public List<PerformedExercise> PerformedExercises { get; set; } = new List<PerformedExercise>();
    }
}