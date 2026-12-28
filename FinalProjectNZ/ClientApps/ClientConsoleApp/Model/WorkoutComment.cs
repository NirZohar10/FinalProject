using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkoutComment : BaseEntity
    {
        private User user;
        private WorkoutSession workoutSession;
        private string commentText;
        private DateTime createdAt;

        public User User
        {
            get { return user; }
            set { user = value; }
        }

        public WorkoutSession WorkoutSession
        {
            get { return workoutSession; }
            set { workoutSession = value; }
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