using System.ComponentModel.DataAnnotations;

namespace befit.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Display(Name = "Waga")]
        public int Weight { get; set; }

        [Display(Name = "Liczba serii")]
        public int NumOfSeries { get; set; }

        [Display(Name = "Liczba powtórzeń")]
        public int NumOfReps { get; set; }

        [Display(Name = "Id Typu Ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        [Display(Name = "Id ćwiczenia")]
        public virtual ExerciseType? ExerciseType { get; set; }

        [Display(Name = "Id sesji")]
        public int SessionId { get; set; }

        [Display(Name = "Sesja")]
        public virtual Session? Session { get; set; }
    }
}
