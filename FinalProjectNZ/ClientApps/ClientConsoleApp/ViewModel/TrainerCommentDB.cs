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
            TrainerComment trainerComment = entity as TrainerComment;

            trainerComment.Id = (int)reader["Id"];

            trainerComment.Trainer =
                new TrainerDB().SelectById((int)reader["TrainerId"]);

            trainerComment.Trainee =
                new TraineeDB().SelectById((int)reader["TraineeId"]);

            if (reader["WorkoutId"] == DBNull.Value)
                trainerComment.Workout = null;
            else
                trainerComment.Workout =
                    new WorkoutDB().SelectById((int)reader["WorkoutId"]);

            trainerComment.CommentText =
                reader["CommentText"].ToString();

            trainerComment.CreatedAt = (DateTime)reader["CreatedAt"];

            return trainerComment;
        }

        // Read

        public TrainerCommentsList SelectAll()
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl";
            return new TrainerCommentsList(base.Select());
        }

        public TrainerComment SelectById(int id)
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id);
            return new TrainerCommentsList(base.Select()).FirstOrDefault();
        }

        public TrainerCommentsList SelectByTrainer(int trainerId)
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl WHERE TrainerId = @TrainerId";
            command.Parameters.AddWithValue("@TrainerId", trainerId);
            return new TrainerCommentsList(base.Select());
        }

        public TrainerCommentsList SelectByTrainee(int traineeId)
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl WHERE TraineeId = @TraineeId ORDER BY CreatedAt DESC";
            command.Parameters.AddWithValue("@TraineeId", traineeId);
            return new TrainerCommentsList(base.Select());
        }

        public TrainerCommentsList SelectByWorkout(int workoutId)
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl WHERE WorkoutId = @WorkoutId";
            command.Parameters.AddWithValue("@WorkoutId", workoutId);
            return new TrainerCommentsList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainerComment trainerComment = entity as TrainerComment;
            cmd.CommandText = "INSERT INTO TrainerCommentsTbl (TrainerId, TraineeId, WorkoutId, CommentText, CreatedAt) " +
                "VALUES (@TrainerId, @TraineeId, @WorkoutId, @CommentText, @CreatedAt)";
            cmd.Parameters.AddWithValue("@TrainerId", trainerComment.Trainer.Id);
            cmd.Parameters.AddWithValue("@TraineeId", trainerComment.Trainee.Id);
            if (trainerComment.Workout == null)
                cmd.Parameters.AddWithValue("@WorkoutId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@WorkoutId", trainerComment.Workout.Id);
            cmd.Parameters.AddWithValue("@CommentText", trainerComment.CommentText);
            cmd.Parameters.AddWithValue("@CreatedAt", trainerComment.CreatedAt);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainerComment trainerComment = entity as TrainerComment;
            cmd.CommandText = "UPDATE TrainerCommentsTbl SET " +
                "TrainerId = @TrainerId, " +
                "TraineeId = @TraineeId, " +
                "WorkoutId = @WorkoutId, " +
                "CommentText = @CommentText, " +
                "CreatedAt = @CreatedAt " +
                "WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@TrainerId", trainerComment.Trainer.Id);
            cmd.Parameters.AddWithValue("@TraineeId", trainerComment.Trainee.Id);
            if (trainerComment.Workout == null)
                cmd.Parameters.AddWithValue("@WorkoutId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@WorkoutId", trainerComment.Workout.Id);
            cmd.Parameters.AddWithValue("@CommentText", trainerComment.CommentText);
            cmd.Parameters.AddWithValue("@CreatedAt", trainerComment.CreatedAt);
            cmd.Parameters.AddWithValue("@Id", trainerComment.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM TrainerCommentsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<TrainerCommentsList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl";

            return new TrainerCommentsList(await base.SelectAsync());
        }
    }
}
