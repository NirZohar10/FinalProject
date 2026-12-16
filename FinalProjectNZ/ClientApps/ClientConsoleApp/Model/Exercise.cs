using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Exercise : BaseEntity
    {
        private string exerciseName;
        private string muscleGroup;
        private string description;
        private string mediaUrl;

        public string ExerciseName
        {
            get { return exerciseName; }
            set { exerciseName = value; }
        }

        public string MuscleGroup
        {
            get { return muscleGroup; }
            set { muscleGroup = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public string MediaUrl
        {
            get { return mediaUrl; }
            set { mediaUrl = value; }
        }
    }
}
