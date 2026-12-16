using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkoutExercise : BaseEntity
    {
        private Workout workout;
        private Exercise exercise;
        private int orderIndex;
        private int targetSetsCount;

        public Workout Workout
        {
            get { return workout; }
            set { workout = value; }
        }

        public Exercise Exercise
        {
            get { return exercise; }
            set { exercise = value; }
        }

        public int OrderIndex
        {
            get { return orderIndex; }
            set { orderIndex = value; }
        }

        public int TargetSetsCount
        {
            get { return targetSetsCount; }
            set { targetSetsCount = value; }
        }
    }
}