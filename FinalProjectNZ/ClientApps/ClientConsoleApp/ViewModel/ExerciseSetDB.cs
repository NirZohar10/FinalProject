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
            ExerciseSet exerciseSet = (ExerciseSet)entity;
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
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            return new ExerciseSetsList(base.Select()).FirstOrDefault();
        }

        public ExerciseSetsList SelectBySession(int sessionId)
        {
            command.CommandText = "SELECT * FROM ExerciseSetsTbl WHERE WorkoutSessionId = @SessionId ORDER BY WorkoutExerciseId, SetNumber";
            command.Parameters.Add("@SessionId", SqlDbType.Int).Value = sessionId;
            return new ExerciseSetsList(base.Select());
        }

        public ExerciseSetsList SelectByWorkoutExercise(int workoutExerciseId)
        {
            command.CommandText = "SELECT * FROM ExerciseSetsTbl WHERE WorkoutExerciseId = @WorkoutExerciseId";
            command.Parameters.Add("@WorkoutExerciseId", SqlDbType.Int).Value = workoutExerciseId;
            return new ExerciseSetsList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            ExerciseSet exerciseSet = (ExerciseSet)entity;
            cmd.CommandText = "INSERT INTO ExerciseSetsTbl (WorkoutExerciseId, WorkoutSessionId, SetNumber, Weight, Reps, SetType, Intensity) " +
                "VALUES (@WorkoutExerciseId, @WorkoutSessionId, @SetNumber, @Weight, @Reps, @SetType, @Intensity)";
            AddParameter(cmd, "@WorkoutExerciseId", SqlDbType.Int, RequiredId(exerciseSet.WorkoutExercise));
            AddParameter(cmd, "@WorkoutSessionId", SqlDbType.Int, RequiredId(exerciseSet.WorkoutSession));
            AddParameter(cmd, "@SetNumber", SqlDbType.Int, exerciseSet.SetNumber);
            AddParameter(cmd, "@Weight", SqlDbType.Float, exerciseSet.Weight);
            AddParameter(cmd, "@Reps", SqlDbType.Int, exerciseSet.Reps);
            AddParameter(cmd, "@SetType", SqlDbType.NVarChar, exerciseSet.SetType, 30);
            AddParameter(cmd, "@Intensity", SqlDbType.NVarChar, exerciseSet.Intensity, 30);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            ExerciseSet exerciseSet = (ExerciseSet)entity;
            cmd.CommandText = "UPDATE ExerciseSetsTbl SET " +
                "WorkoutExerciseId = @WorkoutExerciseId, " +
                "WorkoutSessionId = @WorkoutSessionId, " +
                "SetNumber = @SetNumber, " +
                "Weight = @Weight, " +
                "Reps = @Reps, " +
                "SetType = @SetType, " +
                "Intensity = @Intensity " +
                "WHERE Id = @Id";
            AddParameter(cmd, "@WorkoutExerciseId", SqlDbType.Int, RequiredId(exerciseSet.WorkoutExercise));
            AddParameter(cmd, "@WorkoutSessionId", SqlDbType.Int, RequiredId(exerciseSet.WorkoutSession));
            AddParameter(cmd, "@SetNumber", SqlDbType.Int, exerciseSet.SetNumber);
            AddParameter(cmd, "@Weight", SqlDbType.Float, exerciseSet.Weight);
            AddParameter(cmd, "@Reps", SqlDbType.Int, exerciseSet.Reps);
            AddParameter(cmd, "@SetType", SqlDbType.NVarChar, exerciseSet.SetType, 30);
            AddParameter(cmd, "@Intensity", SqlDbType.NVarChar, exerciseSet.Intensity, 30);
            AddParameter(cmd, "@Id", SqlDbType.Int, exerciseSet.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM ExerciseSetsTbl WHERE Id = @Id";
            AddParameter(cmd, "@Id", SqlDbType.Int, entity.Id);
        }
    }
}
