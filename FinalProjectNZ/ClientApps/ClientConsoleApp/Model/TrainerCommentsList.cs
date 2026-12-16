using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TrainerCommentsList : List<TrainerComment>
    {
        public TrainerCommentsList() { }

        public TrainerCommentsList(IEnumerable<TrainerComment> list)
            : base(list) { }

        public TrainerCommentsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<TrainerComment>().ToList()) { }

        public TrainerCommentsList FilterByTrainee(int traineeId)
        {
            return new TrainerCommentsList(
                this.Where(c => c.Trainee != null &&
                                c.Trainee.Id == traineeId));
        }

        public TrainerCommentsList FilterByTrainer(int trainerId)
        {
            return new TrainerCommentsList(
                this.Where(c => c.Trainer != null &&
                                c.Trainer.Id == trainerId));
        }

        public TrainerCommentsList FilterByWorkout(int workoutId)
        {
            return new TrainerCommentsList(
                this.Where(c => c.Workout != null &&
                                c.Workout.Id == workoutId));
        }

        public TrainerCommentsList OrderByDate()
        {
            return new TrainerCommentsList(
                this.OrderByDescending(c => c.CreatedAt));
        }
    }
}