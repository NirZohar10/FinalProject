using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ExercisesList : List<Exercise>
    {
        public ExercisesList() { }

        public ExercisesList(IEnumerable<Exercise> list)
            : base(list) { }

        public ExercisesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Exercise>().ToList()) { }

        public ExercisesList FilterByMuscleGroup(string muscleGroup)
        {
            return new ExercisesList(
                this.Where(e => e.MuscleGroup == muscleGroup));
        }

        public ExercisesList OrderByName()
        {
            return new ExercisesList(
                this.OrderBy(e => e.ExerciseName));
        }

        public ExercisesList SearchByName(string keyword)
        {
            return new ExercisesList(
                this.Where(e => e.ExerciseName != null &&
                                e.ExerciseName.Contains(keyword)));
        }
    }
}
