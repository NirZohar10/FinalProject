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
            WeeklySchedule weeklySchedule = entity as WeeklySchedule;

            weeklySchedule.Id = (int)reader["Id"];

            weeklySchedule.Trainee =
                new TraineeDB().SelectById((int)reader["TraineeId"]);

            weeklySchedule.Workout =
                new WorkoutDB().SelectById((int)reader["WorkoutId"]);

            weeklySchedule.DayOfWeek = (int)reader["DayOfWeek"];

            weeklySchedule.Notes = reader["Notes"] == DBNull.Value
                ? null : reader["Notes"].ToString();

            return weeklySchedule;
        }

        // Read

        public WeeklySchedulesList SelectAll()
        {
            command.CommandText = "SELECT * FROM WeeklySchedulesTbl";
            return new WeeklySchedulesList(base.Select());
        }

        public WeeklySchedule SelectById(int id)
        {
            command.CommandText = "SELECT * FROM WeeklySchedulesTbl WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id);
            return new WeeklySchedulesList(base.Select()).FirstOrDefault();
        }

        public WeeklySchedulesList SelectByTrainee(int traineeId)
        {
            command.CommandText = "SELECT * FROM WeeklySchedulesTbl WHERE TraineeId = @TraineeId ORDER BY DayOfWeek";
            command.Parameters.AddWithValue("@TraineeId", traineeId);
            return new WeeklySchedulesList(base.Select());
        }

        public WeeklySchedulesList SelectByDay(int day)
        {
            command.CommandText = "SELECT * FROM WeeklySchedulesTbl WHERE DayOfWeek = @Day";
            command.Parameters.AddWithValue("@Day", day);
            return new WeeklySchedulesList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            WeeklySchedule weeklySchedule = entity as WeeklySchedule;
            cmd.CommandText = "INSERT INTO WeeklySchedulesTbl (TraineeId, WorkoutId, DayOfWeek, Notes) " +
                "VALUES (@TraineeId, @WorkoutId, @DayOfWeek, @Notes)";
            cmd.Parameters.AddWithValue("@TraineeId", weeklySchedule.Trainee.Id);
            cmd.Parameters.AddWithValue("@WorkoutId", weeklySchedule.Workout.Id);
            cmd.Parameters.AddWithValue("@DayOfWeek", weeklySchedule.DayOfWeek);
            if (weeklySchedule.Notes == null)
                cmd.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Notes", weeklySchedule.Notes);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            WeeklySchedule weeklySchedule = entity as WeeklySchedule;
            cmd.CommandText = "UPDATE WeeklySchedulesTbl SET " +
                "TraineeId = @TraineeId, " +
                "WorkoutId = @WorkoutId, " +
                "DayOfWeek = @DayOfWeek, " +
                "Notes = @Notes " +
                "WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@TraineeId", weeklySchedule.Trainee.Id);
            cmd.Parameters.AddWithValue("@WorkoutId", weeklySchedule.Workout.Id);
            cmd.Parameters.AddWithValue("@DayOfWeek", weeklySchedule.DayOfWeek);
            if (weeklySchedule.Notes == null)
                cmd.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Notes", weeklySchedule.Notes);
            cmd.Parameters.AddWithValue("@Id", weeklySchedule.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM WeeklySchedulesTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<WeeklySchedulesList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM WeeklySchedulesTbl";

            return new WeeklySchedulesList(await base.SelectAsync());
        }
    }
}
