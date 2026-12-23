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
    public class WorkoutSessionDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new WorkoutSession();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            WorkoutSession workoutSession = entity as WorkoutSession;
            workoutSession.Id = (int)reader["Id"];
            workoutSession.Workout = new WorkoutDB().SelectById((int)reader["WorkoutId"]);
            workoutSession.Trainee = new UserDB().SelectById((int)reader["TraineeId"]);
            workoutSession.WorkoutDate = (DateTime)reader["WorkoutDate"];
            workoutSession.IsCompleted = (bool)reader["IsCompleted"];
            return workoutSession;
        }

        // Read

        public WorkoutSessionsList SelectAll()
        {
            command.CommandText = "SELECT * FROM WorkoutSessionsTbl";
            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSession SelectById(int id)
        {
            command.CommandText = "SELECT * FROM WorkoutSessionsTbl WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id);
            return new WorkoutSessionsList(base.Select()).FirstOrDefault();
        }

        public WorkoutSessionsList SelectByWorkout(int workoutId)
        {
            command.CommandText = "SELECT * FROM WorkoutSessionsTbl WHERE WorkoutId = @WorkoutId";
            command.Parameters.AddWithValue("@WorkoutId", workoutId);
            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSessionsList SelectByTrainee(int traineeId)
        {
            command.CommandText = "SELECT * FROM WorkoutSessionsTbl WHERE TraineeId = @TraineeId ORDER BY WorkoutDate DESC";
            command.Parameters.AddWithValue("@TraineeId", traineeId);
            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSessionsList SelectCompleted()
        {
            command.CommandText = "SELECT * FROM WorkoutSessionsTbl WHERE IsCompleted = 1";
            return new WorkoutSessionsList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutSession workoutSession = entity as WorkoutSession;
            cmd.CommandText = "INSERT INTO WorkoutSessionsTbl (WorkoutId, TraineeId, WorkoutDate, IsCompleted) " +
                "VALUES (@WorkoutId, @TraineeId, @WorkoutDate, @IsCompleted)";
            cmd.Parameters.AddWithValue("@WorkoutId", workoutSession.Workout.Id);
            cmd.Parameters.AddWithValue("@TraineeId", workoutSession.Trainee.Id);
            cmd.Parameters.AddWithValue("@WorkoutDate", workoutSession.WorkoutDate);
            cmd.Parameters.AddWithValue("@IsCompleted", workoutSession.IsCompleted);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutSession workoutSession = entity as WorkoutSession;
            cmd.CommandText = "UPDATE WorkoutSessionsTbl SET " +
                "WorkoutId = @WorkoutId, " +
                "TraineeId = @TraineeId, " +
                "WorkoutDate = @WorkoutDate, " +
                "IsCompleted = @IsCompleted " +
                "WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@WorkoutId", workoutSession.Workout.Id);
            cmd.Parameters.AddWithValue("@TraineeId", workoutSession.Trainee.Id);
            cmd.Parameters.AddWithValue("@WorkoutDate", workoutSession.WorkoutDate);
            cmd.Parameters.AddWithValue("@IsCompleted", workoutSession.IsCompleted);
            cmd.Parameters.AddWithValue("@Id", workoutSession.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM WorkoutSessionsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
    }
}
