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
            WorkoutSession workoutSession = (WorkoutSession)entity;

            workoutSession.Id = (int)reader["Id"];

            WorkoutDB workoutDB = new WorkoutDB();
            UserDB userDB = new UserDB();

            workoutSession.Workout =
                workoutDB.SelectById((int)reader["WorkoutId"]);

            workoutSession.Trainee =
                userDB.SelectById((int)reader["TraineeId"]);

            workoutSession.WorkoutDate = (DateTime)reader["WorkoutDate"];
            workoutSession.IsCompleted = (bool)reader["IsCompleted"];

            return workoutSession;
        }

        public WorkoutSessionsList SelectAll()
        {
            command.CommandText = "SELECT * FROM WorkoutSessionsTbl";

            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSession SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM WorkoutSessionsTbl WHERE Id = @Id";

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return new WorkoutSessionsList(base.Select()).FirstOrDefault();
        }

        public WorkoutSessionsList SelectByWorkout(int workoutId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutSessionsTbl WHERE WorkoutId = @WorkoutId";

            command.Parameters.Add("@WorkoutId", SqlDbType.Int).Value = workoutId;

            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSessionsList SelectByTrainee(int traineeId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutSessionsTbl WHERE TraineeId = @TraineeId ORDER BY WorkoutDate DESC";

            command.Parameters.Add("@TraineeId", SqlDbType.Int).Value = traineeId;

            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSessionsList SelectCompleted()
        {
            command.CommandText =
                "SELECT * FROM WorkoutSessionsTbl WHERE IsCompleted = 1";

            return new WorkoutSessionsList(base.Select());
        }
    }
}