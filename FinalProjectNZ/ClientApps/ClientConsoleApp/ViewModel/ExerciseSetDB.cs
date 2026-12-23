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
            exerciseSet.WorkoutExercise = new WorkoutExerciseDB().SelectById((int)reader["WorkoutExerciseId"]);
            exerciseSet.WorkoutSession = new WorkoutSessionDB().SelectById((int)reader["WorkoutSessionId"]);
            exerciseSet.SetNumber = (int)reader["SetNumber"];
            exerciseSet.Weight = (double)reader["Weight"];
            exerciseSet.Reps = (int)reader["Reps"];
            exerciseSet.SetType = reader["SetType"].ToString();
            exerciseSet.Intensity = reader["Intensity"] == DBNull.Value ? null : reader["Intensity"].ToString();
            return exerciseSet;
        }

        // Read

        public ExerciseSetsList SelectAll()
        {
            command.CommandText = "SELECT * FROM ExerciseSetsTbl";
            return new ExerciseSetsList(base.Select());
        }

        public ExerciseSet SelectById(int id)
        {
            command.CommandText = "SELECT * FROM ExerciseSetsTbl WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id);
            return new ExerciseSetsList(base.Select()).FirstOrDefault();
        }

        public ExerciseSetsList SelectBySession(int sessionId)
        {
            command.CommandText = "SELECT * FROM ExerciseSetsTbl WHERE WorkoutSessionId = @SessionId ORDER BY WorkoutExerciseId, SetNumber";
            command.Parameters.AddWithValue("@SessionId", sessionId);
            return new ExerciseSetsList(base.Select());
        }

        public ExerciseSetsList SelectByWorkoutExercise(int workoutExerciseId)
        {
            command.CommandText = "SELECT * FROM ExerciseSetsTbl WHERE WorkoutExerciseId = @WorkoutExerciseId";
            command.Parameters.AddWithValue("@WorkoutExerciseId", workoutExerciseId);
            return new ExerciseSetsList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            ExerciseSet exerciseSet = entity as ExerciseSet;
            cmd.CommandText = "INSERT INTO ExerciseSetsTbl (WorkoutExerciseId, WorkoutSessionId, SetNumber, Weight, Reps, SetType, Intensity) " +
                "VALUES (@WorkoutExerciseId, @WorkoutSessionId, @SetNumber, @Weight, @Reps, @SetType, @Intensity)";
            cmd.Parameters.AddWithValue("@WorkoutExerciseId", exerciseSet.WorkoutExercise.Id);
            cmd.Parameters.AddWithValue("@WorkoutSessionId", exerciseSet.WorkoutSession.Id);
            cmd.Parameters.AddWithValue("@SetNumber", exerciseSet.SetNumber);
            cmd.Parameters.AddWithValue("@Weight", exerciseSet.Weight);
            cmd.Parameters.AddWithValue("@Reps", exerciseSet.Reps);
            cmd.Parameters.AddWithValue("@SetType", exerciseSet.SetType);
            if (exerciseSet.Intensity == null)
                cmd.Parameters.AddWithValue("@Intensity", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Intensity", exerciseSet.Intensity);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            ExerciseSet exerciseSet = entity as ExerciseSet;
            cmd.CommandText = "UPDATE ExerciseSetsTbl SET " +
                "WorkoutExerciseId = @WorkoutExerciseId, " +
                "WorkoutSessionId = @WorkoutSessionId, " +
                "SetNumber = @SetNumber, " +
                "Weight = @Weight, " +
                "Reps = @Reps, " +
                "SetType = @SetType, " +
                "Intensity = @Intensity " +
                "WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@WorkoutExerciseId", exerciseSet.WorkoutExercise.Id);
            cmd.Parameters.AddWithValue("@WorkoutSessionId", exerciseSet.WorkoutSession.Id);
            cmd.Parameters.AddWithValue("@SetNumber", exerciseSet.SetNumber);
            cmd.Parameters.AddWithValue("@Weight", exerciseSet.Weight);
            cmd.Parameters.AddWithValue("@Reps", exerciseSet.Reps);
            cmd.Parameters.AddWithValue("@SetType", exerciseSet.SetType);
            if (exerciseSet.Intensity == null)
                cmd.Parameters.AddWithValue("@Intensity", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Intensity", exerciseSet.Intensity);
            cmd.Parameters.AddWithValue("@Id", exerciseSet.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM ExerciseSetsTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
    }
}
