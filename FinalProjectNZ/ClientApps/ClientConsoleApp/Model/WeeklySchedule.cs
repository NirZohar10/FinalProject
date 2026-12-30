using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WeeklySchedule : BaseEntity
    {
        private Trainee trainee;
        private Workout workout;
        private int dayOfWeek;
        private string notes;

        public Trainee Trainee
        {
            get { return trainee; }
            set { trainee = value; }
        }

        public Workout Workout
        {
            get { return workout; }
            set { workout = value; }
        }

        public int DayOfWeek
        {
            get { return dayOfWeek; }
            set { dayOfWeek = value; }
        }

        public string Notes
        {
            get { return notes; }
            set { notes = value; }
        }
    }
}