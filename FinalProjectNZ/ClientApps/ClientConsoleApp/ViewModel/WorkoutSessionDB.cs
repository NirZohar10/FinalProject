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

            workoutSession.Workout =
                new WorkoutDB().SelectById((int)reader["WorkoutId"]);

            workoutSession.Trainee =
                new TraineeDB().SelectById((int)reader["TraineeId"]);

            workoutSession.WorkoutDate = (DateTime)reader["WorkoutDate"];

            workoutSession.IsCompleted = (bool)reader["IsCompleted"];

            workoutSession.Notes = reader["Notes"] == DBNull.Value
                ? null : reader["Notes"].ToString();

            workoutSession.Visibility = reader["Visibility"].ToString();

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

            command.Parameters.AddWithValue("@Id", id);

            return new WorkoutSessionsList(base.Select()).FirstOrDefault();
        }

        public WorkoutSessionsList SelectByWorkout(int workoutId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutSessionsTbl WHERE WorkoutId = @WorkoutId";

            command.Parameters.AddWithValue("@WorkoutId", workoutId);

            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSessionsList SelectByTrainee(int traineeId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutSessionsTbl " +
                "WHERE TraineeId = @TraineeId " +
                "ORDER BY WorkoutDate DESC";

            command.Parameters.AddWithValue("@TraineeId", traineeId);

            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSessionsList SelectCompleted()
        {
            command.CommandText =
                "SELECT * FROM WorkoutSessionsTbl WHERE IsCompleted = 1";

            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSessionsList SelectPublic()
        {
            command.CommandText =
                "SELECT * FROM WorkoutSessionsTbl " +
                "WHERE Visibility = 'Public' AND IsCompleted = 1 " +
                "ORDER BY WorkoutDate DESC, Id DESC";

            return new WorkoutSessionsList(base.Select());
        }

        public WorkoutSessionsList SelectFriendsFeed(int userId)
        {
            command.CommandText =
                "SELECT s.* FROM WorkoutSessionsTbl s " +
                "INNER JOIN UsersTbl u ON s.TraineeId = u.PersonId " +
                "WHERE s.IsCompleted = 1 " +
                "AND s.Visibility IN ('Public', 'Friends') " +
                "AND EXISTS (" +
                "SELECT 1 FROM FriendshipsTbl f " +
                "WHERE f.Status = 'Accepted' " +
                "AND ((f.SenderId = @UserId AND f.ReceiverId = u.Id) " +
                "OR (f.ReceiverId = @UserId AND f.SenderId = u.Id))) " +
                "ORDER BY s.WorkoutDate DESC, s.Id DESC";

            command.Parameters.AddWithValue("@UserId", userId);

            return new WorkoutSessionsList(base.Select());
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutSession session = entity as WorkoutSession;

            cmd.CommandText =
                "INSERT INTO WorkoutSessionsTbl " +
                "(WorkoutId, TraineeId, WorkoutDate, IsCompleted, Notes, Visibility) " +
                "VALUES (@WorkoutId, @TraineeId, @WorkoutDate, @IsCompleted, @Notes, @Visibility)";

            cmd.Parameters.AddWithValue("@WorkoutId", session.Workout.Id);
            cmd.Parameters.AddWithValue("@TraineeId", session.Trainee.Id);
            cmd.Parameters.AddWithValue("@WorkoutDate", session.WorkoutDate);
            cmd.Parameters.AddWithValue("@IsCompleted", session.IsCompleted);
            cmd.Parameters.AddWithValue("@Visibility", session.Visibility);

            if (session.Notes == null)
                cmd.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Notes", session.Notes);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutSession session = entity as WorkoutSession;

            cmd.CommandText =
                "UPDATE WorkoutSessionsTbl SET " +
                "WorkoutId = @WorkoutId, " +
                "TraineeId = @TraineeId, " +
                "WorkoutDate = @WorkoutDate, " +
                "IsCompleted = @IsCompleted, " +
                "Notes = @Notes, " +
                "Visibility = @Visibility " +
                "WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@WorkoutId", session.Workout.Id);
            cmd.Parameters.AddWithValue("@TraineeId", session.Trainee.Id);
            cmd.Parameters.AddWithValue("@WorkoutDate", session.WorkoutDate);
            cmd.Parameters.AddWithValue("@IsCompleted", session.IsCompleted);
            cmd.Parameters.AddWithValue("@Visibility", session.Visibility);
            cmd.Parameters.AddWithValue("@Id", session.Id);

            if (session.Notes == null)
                cmd.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Notes", session.Notes);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM WorkoutSessionsTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<WorkoutSessionsList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM WorkoutSessionsTbl";

            return new WorkoutSessionsList(await base.SelectAsync());
        }
    }
}