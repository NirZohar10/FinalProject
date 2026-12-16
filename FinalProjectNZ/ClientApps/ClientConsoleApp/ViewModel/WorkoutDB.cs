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

            workout.Goal = reader["Goal"] == DBNull.Value
                ? null : reader["Goal"].ToString();

            UserDB userDB = new UserDB();

            workout.CreatedByTrainer =
                userDB.SelectById((int)reader["CreatedByTrainerId"]);

            workout.AssignedTrainee =
                userDB.SelectById((int)reader["AssignedTraineeId"]);

            return workout;
        }

        public WorkoutsList SelectAll()
        {
            command.CommandText = "SELECT * FROM WorkoutsTbl";

            return new WorkoutsList(base.Select());
        }

        public Workout SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl WHERE Id = @Id";

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return new WorkoutsList(base.Select()).FirstOrDefault();
        }

        public WorkoutsList SelectByName(string name)
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl WHERE WorkoutName = @Name";

            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;

            return new WorkoutsList(base.Select());
        }

        public WorkoutsList SelectByTrainer(int trainerId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl WHERE CreatedByTrainerId = @TrainerId";

            command.Parameters.Add("@TrainerId", SqlDbType.Int).Value = trainerId;

            return new WorkoutsList(base.Select());
        }

        public WorkoutsList SelectByTrainee(int traineeId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutsTbl WHERE AssignedTraineeId = @TraineeId";

            command.Parameters.Add("@TraineeId", SqlDbType.Int).Value = traineeId;

            return new WorkoutsList(base.Select());
        }
    }
}