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
    public class ExerciseSetDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new ExerciseSet();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            ExerciseSet exerciseSet = entity as ExerciseSet;

            exerciseSet.Id = (int)reader["Id"];

            exerciseSet.WorkoutExercise =
                new WorkoutExerciseDB().SelectById(
                    (int)reader["WorkoutExerciseId"]);

            exerciseSet.WorkoutSession =
                new WorkoutSessionDB().SelectById(
                    (int)reader["WorkoutSessionId"]);

            exerciseSet.SetNumber = (int)reader["SetNumber"];

            exerciseSet.Weight = (double)reader["Weight"];

            exerciseSet.Reps = (int)reader["Reps"];

            exerciseSet.SetType = reader["SetType"].ToString();

            if (reader["Intensity"] == DBNull.Value)
                exerciseSet.Intensity = null;
            else
                exerciseSet.Intensity =
                    reader["Intensity"].ToString();

            return exerciseSet;
        }


        // SELECT


        public ExerciseSetsList SelectAll()
        {
            command.CommandText =
                "SELECT * FROM ExerciseSetsTbl";

            return new ExerciseSetsList(base.Select());
        }


        public ExerciseSet SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM ExerciseSetsTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new ExerciseSetsList(base.Select())
                .FirstOrDefault();
        }


        public ExerciseSetsList SelectBySession(int sessionId)
        {
            command.CommandText =
                "SELECT * FROM ExerciseSetsTbl " +
                "WHERE WorkoutSessionId = @SessionId " +
                "ORDER BY WorkoutExerciseId, SetNumber";

            command.Parameters.AddWithValue(
                "@SessionId", sessionId);

            return new ExerciseSetsList(base.Select());
        }


        public ExerciseSetsList SelectByWorkoutExercise(
            int workoutExerciseId)
        {
            command.CommandText =
                "SELECT * FROM ExerciseSetsTbl " +
                "WHERE WorkoutExerciseId = @WorkoutExerciseId";

            command.Parameters.AddWithValue(
                "@WorkoutExerciseId", workoutExerciseId);

            return new ExerciseSetsList(base.Select());
        }


        // Previous set in the same workout


        public ExerciseSet SelectPreviousWorkoutSet(
            int currentSessionId,
            int workoutExerciseId,
            int setNumber)
        {
            command.CommandText =
                "SELECT es.* FROM ExerciseSetsTbl es " +

                "WHERE es.WorkoutExerciseId = @WorkoutExerciseId " +
                "AND es.SetNumber = @SetNumber " +

                "AND es.WorkoutSessionId = " +

                "(SELECT TOP 1 previous.Id " +

                "FROM WorkoutSessionsTbl previous " +

                "INNER JOIN WorkoutSessionsTbl currentSession " +
                "ON currentSession.Id = @CurrentSessionId " +

                "INNER JOIN WorkoutExercisesTbl we " +
                "ON we.Id = @WorkoutExerciseId " +
                "AND we.WorkoutId = currentSession.WorkoutId " +

                "WHERE previous.WorkoutId = currentSession.WorkoutId " +
                "AND previous.TraineeId = currentSession.TraineeId " +
                "AND previous.IsCompleted = 1 " +

                "AND (previous.WorkoutDate < currentSession.WorkoutDate " +
                "OR (previous.WorkoutDate = currentSession.WorkoutDate " +
                "AND previous.Id < currentSession.Id)) " +

                "ORDER BY previous.WorkoutDate DESC, previous.Id DESC)";

            command.Parameters.AddWithValue(
                "@CurrentSessionId", currentSessionId);

            command.Parameters.AddWithValue(
                "@WorkoutExerciseId", workoutExerciseId);

            command.Parameters.AddWithValue(
                "@SetNumber", setNumber);

            return new ExerciseSetsList(base.Select())
                .FirstOrDefault();
        }


        // Previous set of the same exercise in any workout


        public ExerciseSet SelectPreviousExerciseSet(
            int currentSessionId,
            int workoutExerciseId,
            int setNumber)
        {
            command.CommandText =

                "WITH PreviousExercise AS " +

                "(SELECT TOP 1 es.WorkoutSessionId, " +
                "es.WorkoutExerciseId " +

                "FROM ExerciseSetsTbl es " +

                "INNER JOIN WorkoutSessionsTbl previous " +
                "ON es.WorkoutSessionId = previous.Id " +

                "INNER JOIN WorkoutExercisesTbl we " +
                "ON es.WorkoutExerciseId = we.Id " +

                "INNER JOIN WorkoutSessionsTbl currentSession " +
                "ON currentSession.Id = @CurrentSessionId " +

                "INNER JOIN WorkoutExercisesTbl currentExercise " +
                "ON currentExercise.Id = @WorkoutExerciseId " +
                "AND currentExercise.WorkoutId = currentSession.WorkoutId " +

                "WHERE previous.TraineeId = currentSession.TraineeId " +
                "AND previous.IsCompleted = 1 " +

                "AND we.ExerciseId = currentExercise.ExerciseId " +
                "AND we.WorkoutId = previous.WorkoutId " +

                "AND (previous.WorkoutDate < currentSession.WorkoutDate " +
                "OR (previous.WorkoutDate = currentSession.WorkoutDate " +
                "AND previous.Id < currentSession.Id)) " +

                "ORDER BY previous.WorkoutDate DESC, " +
                "previous.Id DESC, we.OrderIndex DESC) " +

                "SELECT es.* FROM ExerciseSetsTbl es " +

                "INNER JOIN PreviousExercise p " +
                "ON es.WorkoutSessionId = p.WorkoutSessionId " +
                "AND es.WorkoutExerciseId = p.WorkoutExerciseId " +

                "WHERE es.SetNumber = @SetNumber";

            command.Parameters.AddWithValue(
                "@CurrentSessionId", currentSessionId);

            command.Parameters.AddWithValue(
                "@WorkoutExerciseId", workoutExerciseId);

            command.Parameters.AddWithValue(
                "@SetNumber", setNumber);

            return new ExerciseSetsList(base.Select())
                .FirstOrDefault();
        }


        // INSERT


        protected override void CreateInsertSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            ExerciseSet exerciseSet = entity as ExerciseSet;

            cmd.CommandText =
                "INSERT INTO ExerciseSetsTbl " +
                "(WorkoutExerciseId, WorkoutSessionId, SetNumber, " +
                "Weight, Reps, SetType, Intensity) " +

                "VALUES (@WorkoutExerciseId, @WorkoutSessionId, " +
                "@SetNumber, @Weight, @Reps, @SetType, @Intensity)";

            cmd.Parameters.AddWithValue(
                "@WorkoutExerciseId",
                exerciseSet.WorkoutExercise.Id);

            cmd.Parameters.AddWithValue(
                "@WorkoutSessionId",
                exerciseSet.WorkoutSession.Id);

            cmd.Parameters.AddWithValue(
                "@SetNumber", exerciseSet.SetNumber);

            cmd.Parameters.AddWithValue(
                "@Weight", exerciseSet.Weight);

            cmd.Parameters.AddWithValue(
                "@Reps", exerciseSet.Reps);

            cmd.Parameters.AddWithValue(
                "@SetType", exerciseSet.SetType);

            if (exerciseSet.Intensity == null)
                cmd.Parameters.AddWithValue(
                    "@Intensity", DBNull.Value);
            else
                cmd.Parameters.AddWithValue(
                    "@Intensity", exerciseSet.Intensity);
        }


        // UPDATE


        protected override void CreateUpdateSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            ExerciseSet exerciseSet = entity as ExerciseSet;

            cmd.CommandText =
                "UPDATE ExerciseSetsTbl SET " +

                "WorkoutExerciseId = @WorkoutExerciseId, " +
                "WorkoutSessionId = @WorkoutSessionId, " +
                "SetNumber = @SetNumber, " +
                "Weight = @Weight, " +
                "Reps = @Reps, " +
                "SetType = @SetType, " +
                "Intensity = @Intensity " +

                "WHERE Id = @Id";

            cmd.Parameters.AddWithValue(
                "@WorkoutExerciseId",
                exerciseSet.WorkoutExercise.Id);

            cmd.Parameters.AddWithValue(
                "@WorkoutSessionId",
                exerciseSet.WorkoutSession.Id);

            cmd.Parameters.AddWithValue(
                "@SetNumber", exerciseSet.SetNumber);

            cmd.Parameters.AddWithValue(
                "@Weight", exerciseSet.Weight);

            cmd.Parameters.AddWithValue(
                "@Reps", exerciseSet.Reps);

            cmd.Parameters.AddWithValue(
                "@SetType", exerciseSet.SetType);

            if (exerciseSet.Intensity == null)
                cmd.Parameters.AddWithValue(
                    "@Intensity", DBNull.Value);
            else
                cmd.Parameters.AddWithValue(
                    "@Intensity", exerciseSet.Intensity);

            cmd.Parameters.AddWithValue(
                "@Id", exerciseSet.Id);
        }


        // DELETE


        protected override void CreateDeleteSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM ExerciseSetsTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<ExerciseSetsList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM ExerciseSetsTbl";

            return new ExerciseSetsList(await base.SelectAsync());
        }
    }
}