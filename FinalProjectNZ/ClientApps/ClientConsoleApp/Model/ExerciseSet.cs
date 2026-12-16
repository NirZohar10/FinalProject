using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ExerciseSet : BaseEntity
    {
        private WorkoutExercise workoutExercise;
        private WorkoutSession workoutSession;
        private int setNumber;
        private double weight;
        private int reps;
        private string setType;
        private string intensity;

        public WorkoutExercise WorkoutExercise
        {
            get { return workoutExercise; }
            set { workoutExercise = value; }
        }

        public WorkoutSession WorkoutSession
        {
            get { return workoutSession; }
            set { workoutSession = value; }
        }

        public int SetNumber
        {
            get { return setNumber; }
            set { setNumber = value; }
        }

        public double Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        public int Reps
        {
            get { return reps; }
            set { reps = value; }
        }

        public string SetType
        {
            get { return setType; }
            set { setType = value; }
        }

        public string Intensity
        {
            get { return intensity; }
            set { intensity = value; }
        }

        public double Volume
        {
            get { return weight * reps; }
        }
    }
}