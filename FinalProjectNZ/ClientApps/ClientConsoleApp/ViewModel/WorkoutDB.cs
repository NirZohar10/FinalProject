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
            Workout workout = entity as Workout;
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
            command.Parameters.AddWithValue("@Id", id);
            return new WorkoutsList(base.Select()).FirstOrDefault();
        }

        public WorkoutsList SelectByName(string name)
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl WHERE WorkoutName = @Name";
            command.Parameters.AddWithValue("@Name", name);
            return new WorkoutsList(base.Select());
        }

        public WorkoutsList SelectByTrainer(int trainerId)
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl WHERE CreatedByTrainerId = @TrainerId";
            command.Parameters.AddWithValue("@TrainerId", trainerId);
            return new WorkoutsList(base.Select());
        }

        public WorkoutsList SelectByTrainee(int traineeId)
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl WHERE AssignedTraineeId = @TraineeId";
            command.Parameters.AddWithValue("@TraineeId", traineeId);
            return new WorkoutsList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Workout workout = entity as Workout;
            cmd.CommandText = "INSERT INTO WorkoutsTbl (WorkoutName, Goal, CreatedByTrainerId, AssignedTraineeId) " +
                "VALUES (@WorkoutName, @Goal, @CreatedByTrainerId, @AssignedTraineeId)";
            cmd.Parameters.AddWithValue("@WorkoutName", workout.WorkoutName);
            if (workout.Goal == null)
                cmd.Parameters.AddWithValue("@Goal", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Goal", workout.Goal);
            cmd.Parameters.AddWithValue("@CreatedByTrainerId", workout.CreatedByTrainer.Id);
            cmd.Parameters.AddWithValue("@AssignedTraineeId", workout.AssignedTrainee.Id);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Workout workout = entity as Workout;
            cmd.CommandText = "UPDATE WorkoutsTbl SET " +
                "WorkoutName = @WorkoutName, " +
                "Goal = @Goal, " +
                "CreatedByTrainerId = @CreatedByTrainerId, " +
                "AssignedTraineeId = @AssignedTraineeId " +
                "WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@WorkoutName", workout.WorkoutName);
            if (workout.Goal == null)
                cmd.Parameters.AddWithValue("@Goal", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Goal", workout.Goal);
            cmd.Parameters.AddWithValue("@CreatedByTrainerId", workout.CreatedByTrainer.Id);
            cmd.Parameters.AddWithValue("@AssignedTraineeId", workout.AssignedTrainee.Id);
            cmd.Parameters.AddWithValue("@Id", workout.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM WorkoutsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
    }
}
