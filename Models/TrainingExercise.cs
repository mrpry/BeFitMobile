using SQLite;

namespace BeFitMobile.Models
{
    public class TrainingExercise
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int ExerciseTypeId { get; set; }

        [Indexed]
        public int TrainingSessionId { get; set; }

        public double Load { get; set; }

        public int Sets { get; set; }

        public int Repetitions { get; set; }
        
        [Ignore]
        public string ExerciseTypeName { get; set; } // Helper for display
    }
}
