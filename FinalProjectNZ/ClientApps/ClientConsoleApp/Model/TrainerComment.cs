using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TrainerComment : BaseEntity
    {
        private Trainer trainer;
        private Trainee trainee;
        private Workout workout;
        private string commentText;
        private DateTime createdAt;

        public Trainer Trainer
        {
            get { return trainer; }
            set { trainer = value; }
        }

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

        public string CommentText
        {
            get { return commentText; }
            set { commentText = value; }
        }

        public DateTime CreatedAt
        {
            get { return createdAt; }
            set { createdAt = value; }
        }
    }
}