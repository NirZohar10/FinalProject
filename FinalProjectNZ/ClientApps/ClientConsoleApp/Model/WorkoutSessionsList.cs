using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkoutSessionsList : List<WorkoutSession>
    {
        public WorkoutSessionsList() { }

        public WorkoutSessionsList(IEnumerable<WorkoutSession> list)
            : base(list) { }

        public WorkoutSessionsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<WorkoutSession>().ToList()) { }

        public WorkoutSessionsList FilterByTrainee(int traineeId)
        {
            return new WorkoutSessionsList(
                this.Where(w => w.Trainee != null &&
                                w.Trainee.Id == traineeId));
        }

        public WorkoutSessionsList FilterCompleted()
        {
            return new WorkoutSessionsList(
                this.Where(w => w.IsCompleted));
        }

        public WorkoutSessionsList OrderByDate()
        {
            return new WorkoutSessionsList(
                this.OrderByDescending(w => w.WorkoutDate));
        }

        public WorkoutSessionsList FilterByWorkout(int workoutId)
        {
            return new WorkoutSessionsList(
                this.Where(w => w.Workout != null &&
                                w.Workout.Id == workoutId));
        }
    }
}
