using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkoutsList : List<Workout>
    {
        public WorkoutsList() { }

        public WorkoutsList(IEnumerable<Workout> list)
            : base(list) { }

        public WorkoutsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Workout>().ToList()) { }

        public WorkoutsList FilterByTrainee(int traineeId)
        {
            return new WorkoutsList(
                this.Where(w => w.AssignedTrainee != null &&
                                w.AssignedTrainee.Id == traineeId));
        }

        public WorkoutsList FilterByTrainer(int trainerId)
        {
            return new WorkoutsList(
                this.Where(w => w.CreatedByTrainer != null &&
                                w.CreatedByTrainer.Id == trainerId));
        }

        public WorkoutsList OrderByName()
        {
            return new WorkoutsList(
                this.OrderBy(w => w.WorkoutName));
        }
    }
}