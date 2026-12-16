using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ExerciseSetsList : List<ExerciseSet>
    {
        public ExerciseSetsList() { }

        public ExerciseSetsList(IEnumerable<ExerciseSet> list)
            : base(list) { }

        public ExerciseSetsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<ExerciseSet>().ToList()) { }

        public ExerciseSetsList FilterBySession(int sessionId)
        {
            return new ExerciseSetsList(
                this.Where(s => s.WorkoutSession != null &&
                                s.WorkoutSession.Id == sessionId));
        }

        public ExerciseSetsList FilterByExercise(int exerciseId)
        {
            return new ExerciseSetsList(
                this.Where(s => s.WorkoutExercise != null &&
                                s.WorkoutExercise.Exercise != null &&
                                s.WorkoutExercise.Exercise.Id == exerciseId));
        }

        public double TotalVolume()
        {
            return this.Sum(s => s.Volume);
        }

        public int TotalReps()
        {
            return this.Sum(s => s.Reps);
        }

        public double MaxWeight()
        {
            if (this.Count == 0)
                return 0;

            return this.Max(s => s.Weight);
        }

        public ExerciseSetsList OrderBySetNumber()
        {
            return new ExerciseSetsList(
                this.OrderBy(s => s.SetNumber));
        }
    }
}