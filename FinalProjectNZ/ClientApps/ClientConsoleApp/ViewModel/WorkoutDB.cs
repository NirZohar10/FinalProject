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
    public class WorkoutDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Workout();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Workout workout = (Workout)entity;
            workout.Id = (int)reader["Id"];
            workout.WorkoutName = reader["WorkoutName"].ToString();
            workout.Goal = reader["Goal"] == DBNull.Value ? null : reader["Goal"].ToString();
            workout.CreatedByTrainer = new UserDB().SelectById((int)reader["CreatedByTrainerId"]);
            workout.AssignedTrainee = new UserDB().SelectById((int)reader["AssignedTraineeId"]);
            return workout;
        }

        // Read

        public WorkoutsList SelectAll()
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl";
            return new WorkoutsList(base.Select());
        }

        public Workout SelectById(int id)
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl WHERE Id = @Id";
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            return new WorkoutsList(base.Select()).FirstOrDefault();
        }

        public WorkoutsList SelectByName(string name)
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl WHERE WorkoutName = @Name";
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
            return new WorkoutsList(base.Select());
        }

        public WorkoutsList SelectByTrainer(int trainerId)
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl WHERE CreatedByTrainerId = @TrainerId";
            command.Parameters.Add("@TrainerId", SqlDbType.Int).Value = trainerId;
            return new WorkoutsList(base.Select());
        }

        public WorkoutsList SelectByTrainee(int traineeId)
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl WHERE AssignedTraineeId = @TraineeId";
            command.Parameters.Add("@TraineeId", SqlDbType.Int).Value = traineeId;
            return new WorkoutsList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Workout workout = (Workout)entity;
            cmd.CommandText = "INSERT INTO WorkoutsTbl (WorkoutName, Goal, CreatedByTrainerId, AssignedTraineeId) " +
                "VALUES (@WorkoutName, @Goal, @CreatedByTrainerId, @AssignedTraineeId)";
            AddParameter(cmd, "@WorkoutName", SqlDbType.NVarChar, workout.WorkoutName, 100);
            AddParameter(cmd, "@Goal", SqlDbType.NVarChar, workout.Goal, 500);
            AddParameter(cmd, "@CreatedByTrainerId", SqlDbType.Int, RequiredId(workout.CreatedByTrainer));
            AddParameter(cmd, "@AssignedTraineeId", SqlDbType.Int, RequiredId(workout.AssignedTrainee));
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Workout workout = (Workout)entity;
            cmd.CommandText = "UPDATE WorkoutsTbl SET " +
                "WorkoutName = @WorkoutName, " +
                "Goal = @Goal, " +
                "CreatedByTrainerId = @CreatedByTrainerId, " +
                "AssignedTraineeId = @AssignedTraineeId " +
                "WHERE Id = @Id";
            AddParameter(cmd, "@WorkoutName", SqlDbType.NVarChar, workout.WorkoutName, 100);
            AddParameter(cmd, "@Goal", SqlDbType.NVarChar, workout.Goal, 500);
            AddParameter(cmd, "@CreatedByTrainerId", SqlDbType.Int, RequiredId(workout.CreatedByTrainer));
            AddParameter(cmd, "@AssignedTraineeId", SqlDbType.Int, RequiredId(workout.AssignedTrainee));
            AddParameter(cmd, "@Id", SqlDbType.Int, workout.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM WorkoutsTbl WHERE Id = @Id";
            AddParameter(cmd, "@Id", SqlDbType.Int, entity.Id);
        }
    }
}
