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
    public class WeeklyScheduleDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new WeeklySchedule();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            WeeklySchedule weeklySchedule = (WeeklySchedule)entity;

            weeklySchedule.Id = (int)reader["Id"];

            UserDB userDB = new UserDB();
            WorkoutDB workoutDB = new WorkoutDB();

            weeklySchedule.Trainee =
                userDB.SelectById((int)reader["TraineeId"]);

            weeklySchedule.Workout =
                workoutDB.SelectById((int)reader["WorkoutId"]);

            weeklySchedule.DayOfWeek = (int)reader["DayOfWeek"];

            weeklySchedule.Notes = reader["Notes"] == DBNull.Value
                ? null : reader["Notes"].ToString();

            return weeklySchedule;
        }

        public WeeklySchedulesList SelectAll()
        {
            command.CommandText = "SELECT * FROM WeeklySchedulesTbl";

            return new WeeklySchedulesList(base.Select());
        }

        public WeeklySchedule SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM WeeklySchedulesTbl WHERE Id = @Id";

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return new WeeklySchedulesList(base.Select()).FirstOrDefault();
        }

        public WeeklySchedulesList SelectByTrainee(int traineeId)
        {
            command.CommandText =
                "SELECT * FROM WeeklySchedulesTbl WHERE TraineeId = @TraineeId ORDER BY DayOfWeek";

            command.Parameters.Add("@TraineeId", SqlDbType.Int).Value = traineeId;

            return new WeeklySchedulesList(base.Select());
        }

        public WeeklySchedulesList SelectByDay(int day)
        {
            command.CommandText =
                "SELECT * FROM WeeklySchedulesTbl WHERE DayOfWeek = @Day";

            command.Parameters.Add("@Day", SqlDbType.Int).Value = day;

            return new WeeklySchedulesList(base.Select());
        }
    }
}