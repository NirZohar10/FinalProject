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
            trainerComment.Trainer = new UserDB().SelectById((int)reader["TrainerId"]);
            trainerComment.Trainee = new UserDB().SelectById((int)reader["TraineeId"]);
            trainerComment.Workout = reader["WorkoutId"] == DBNull.Value ? null : new WorkoutDB().SelectById((int)reader["WorkoutId"]);
            trainerComment.CommentText = reader["CommentText"].ToString();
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
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            return new TrainerCommentsList(base.Select()).FirstOrDefault();
        }

        public TrainerCommentsList SelectByTrainer(int trainerId)
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl WHERE TrainerId = @TrainerId";
            command.Parameters.Add("@TrainerId", SqlDbType.Int).Value = trainerId;
            return new TrainerCommentsList(base.Select());
        }

        public TrainerCommentsList SelectByTrainee(int traineeId)
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl WHERE TraineeId = @TraineeId ORDER BY CreatedAt DESC";
            command.Parameters.Add("@TraineeId", SqlDbType.Int).Value = traineeId;
            return new TrainerCommentsList(base.Select());
        }

        public TrainerCommentsList SelectByWorkout(int workoutId)
        {
            command.CommandText = "SELECT * FROM TrainerCommentsTbl WHERE WorkoutId = @WorkoutId";
            command.Parameters.Add("@WorkoutId", SqlDbType.Int).Value = workoutId;
            return new TrainerCommentsList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainerComment trainerComment = (TrainerComment)entity;
            cmd.CommandText = "INSERT INTO TrainerCommentsTbl (TrainerId, TraineeId, WorkoutId, CommentText, CreatedAt) " +
                "VALUES (@TrainerId, @TraineeId, @WorkoutId, @CommentText, @CreatedAt)";
            AddParameter(cmd, "@TrainerId", SqlDbType.Int, RequiredId(trainerComment.Trainer));
            AddParameter(cmd, "@TraineeId", SqlDbType.Int, RequiredId(trainerComment.Trainee));
            AddParameter(cmd, "@WorkoutId", SqlDbType.Int, trainerComment.Workout == null ? (object)DBNull.Value : RequiredId(trainerComment.Workout));
            AddParameter(cmd, "@CommentText", SqlDbType.NVarChar, trainerComment.CommentText, 1000);
            AddParameter(cmd, "@CreatedAt", SqlDbType.DateTime, trainerComment.CreatedAt);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            TrainerComment trainerComment = (TrainerComment)entity;
            cmd.CommandText = "UPDATE TrainerCommentsTbl SET " +
                "TrainerId = @TrainerId, " +
                "TraineeId = @TraineeId, " +
                "WorkoutId = @WorkoutId, " +
                "CommentText = @CommentText, " +
                "CreatedAt = @CreatedAt " +
                "WHERE Id = @Id";
            AddParameter(cmd, "@TrainerId", SqlDbType.Int, RequiredId(trainerComment.Trainer));
            AddParameter(cmd, "@TraineeId", SqlDbType.Int, RequiredId(trainerComment.Trainee));
            AddParameter(cmd, "@WorkoutId", SqlDbType.Int, trainerComment.Workout == null ? (object)DBNull.Value : RequiredId(trainerComment.Workout));
            AddParameter(cmd, "@CommentText", SqlDbType.NVarChar, trainerComment.CommentText, 1000);
            AddParameter(cmd, "@CreatedAt", SqlDbType.DateTime, trainerComment.CreatedAt);
            AddParameter(cmd, "@Id", SqlDbType.Int, trainerComment.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM TrainerCommentsTbl WHERE Id = @Id";
            AddParameter(cmd, "@Id", SqlDbType.Int, entity.Id);
        }
    }
}
