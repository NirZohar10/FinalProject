using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkoutSession : BaseEntity
    {
        private Workout workout;
        private Trainee trainee;
        private DateTime workoutDate;
        private bool isCompleted;
        private string notes;
        private string visibility = "Private";

        public Workout Workout
        {
            get { return workout; }
            set { workout = value; }
        }

        public Trainee Trainee
        {
            get { return trainee; }
            set { trainee = value; }
        }

        public DateTime WorkoutDate
        {
            get { return workoutDate; }
            set { workoutDate = value; }
        }

        public bool IsCompleted
        {
            get { return isCompleted; }
            set { isCompleted = value; }
        }

        public string Notes
        {
            get { return notes; }
            set { notes = value; }
        }

        public string Visibility
        {
            get { return visibility; }
            set { visibility = value; }
        }
    }
}