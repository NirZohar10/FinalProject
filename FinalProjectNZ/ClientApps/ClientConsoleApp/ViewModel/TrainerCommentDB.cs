using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Model;

namespace ViewModel
{
    public class TrainerCommentDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new TrainerComment();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            TrainerComment trainerComment = (TrainerComment)entity;

            trainerComment.Id = (int)reader["Id"];

            UserDB userDB = new UserDB();
            WorkoutDB workoutDB = new WorkoutDB();

            trainerComment.Trainer =
                userDB.SelectById((int)reader["TrainerId"]);

            trainerComment.Trainee =
                userDB.SelectById((int)reader["TraineeId"]);

            if (reader["WorkoutId"] != DBNull.Value)
            {
                trainerComment.Workout =
                    workoutDB.SelectById((int)reader["WorkoutId"]);
            }

            trainerComment.CommentText = reader["CommentText"].ToString();
            trainerComment.CreatedAt = (DateTime)reader["CreatedAt"];

            return trainerComment;
        }

        public TrainerCommentsList SelectAll()
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl";

            return new TrainerCommentsList(base.Select());
        }

        public TrainerComment SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM TrainerCommentsTbl WHERE Id = @Id";

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return new TrainerCommentsList(base.Select()).FirstOrDefault();
        }

        public TrainerCommentsList SelectByTrainer(int trainerId)
        {
            command.CommandText =
                "SELECT * FROM TrainerCommentsTbl WHERE TrainerId = @TrainerId";

            command.Parameters.Add("@TrainerId", SqlDbType.Int).Value = trainerId;

            return new TrainerCommentsList(base.Select());
        }

        public TrainerCommentsList SelectByTrainee(int traineeId)
        {
            command.CommandText =
                "SELECT * FROM TrainerCommentsTbl WHERE TraineeId = @TraineeId ORDER BY CreatedAt DESC";

            command.Parameters.Add("@TraineeId", SqlDbType.Int).Value = traineeId;

            return new TrainerCommentsList(base.Select());
        }

        public TrainerCommentsList SelectByWorkout(int workoutId)
        {
            command.CommandText =
                "SELECT * FROM TrainerCommentsTbl WHERE WorkoutId = @WorkoutId";

            command.Parameters.Add("@WorkoutId", SqlDbType.Int).Value = workoutId;

            return new TrainerCommentsList(base.Select());
        }
    }
}