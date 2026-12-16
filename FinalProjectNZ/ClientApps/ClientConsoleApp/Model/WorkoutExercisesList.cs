using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkoutExercisesList : List<WorkoutExercise>
    {
        public WorkoutExercisesList() { }

        public WorkoutExercisesList(IEnumerable<WorkoutExercise> list)
            : base(list) { }

        public WorkoutExercisesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<WorkoutExercise>().ToList()) { }

        public WorkoutExercisesList FilterByWorkout(int workoutId)
        {
            return new WorkoutExercisesList(
                this.Where(w => w.Workout != null &&
                                w.Workout.Id == workoutId)
                    .OrderBy(w => w.OrderIndex));
        }

        public int TotalTargetSets()
        {
            return this.Sum(w => w.TargetSetsCount);
        }

        public WorkoutExercisesList OrderByIndex()
        {
            return new WorkoutExercisesList(
                this.OrderBy(w => w.OrderIndex));
        }
    }
}