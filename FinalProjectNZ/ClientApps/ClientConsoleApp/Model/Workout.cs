using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Workout : BaseEntity
    {
        private string workoutName;
        private string goal;
        private User createdByUser;
        private Trainee assignedTrainee;

        public string WorkoutName
        {
            get { return workoutName; }
            set { workoutName = value; }
        }

        public string Goal
        {
            get { return goal; }
            set { goal = value; }
        }

        public User CreatedByUser
        {
            get { return createdByUser; }
            set { createdByUser = value; }
        }

        public Trainee AssignedTrainee
        {
            get { return assignedTrainee; }
            set { assignedTrainee = value; }
        }
    }
}