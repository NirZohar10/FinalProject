using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TraineesList : List<Trainee>
    {
        public TraineesList() { }

        public TraineesList(IEnumerable<Trainee> list)
            : base(list) { }

        public TraineesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Trainee>().ToList()) { }

        public TraineesList FilterByTrainer(int trainerId)
        {
            return new TraineesList(
                this.Where(t => t.Trainer != null &&
                                t.Trainer.Id == trainerId));
        }
    }
}