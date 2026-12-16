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

            WorkoutExerciseDB workoutExerciseDB = new WorkoutExerciseDB();
            WorkoutSessionDB workoutSessionDB = new WorkoutSessionDB();

            exerciseSet.WorkoutExercise =
                workoutExerciseDB.SelectById((int)reader["WorkoutExerciseId"]);

            exerciseSet.WorkoutSession =
                workoutSessionDB.SelectById((int)reader["WorkoutSessionId"]);

            exerciseSet.SetNumber = (int)reader["SetNumber"];
            exerciseSet.Weight = (double)reader["Weight"];
            exerciseSet.Reps = (int)reader["Reps"];
            exerciseSet.SetType = reader["SetType"].ToString();

            exerciseSet.Intensity = reader["Intensity"] == DBNull.Value
                ? null : reader["Intensity"].ToString();

            return exerciseSet;
        }

        public ExerciseSetsList SelectAll()
        {
            command.CommandText = "SELECT * FROM ExerciseSetsTbl";

            return new ExerciseSetsList(base.Select());
        }

        public ExerciseSet SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM ExerciseSetsTbl WHERE Id = @Id";

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return new ExerciseSetsList(base.Select()).FirstOrDefault();
        }

        public ExerciseSetsList SelectBySession(int sessionId)
        {
            command.CommandText =
                "SELECT * FROM ExerciseSetsTbl WHERE WorkoutSessionId = @SessionId ORDER BY WorkoutExerciseId, SetNumber";

            command.Parameters.Add("@SessionId", SqlDbType.Int).Value = sessionId;

            return new ExerciseSetsList(base.Select());
        }

        public ExerciseSetsList SelectByWorkoutExercise(int workoutExerciseId)
        {
            command.CommandText =
                "SELECT * FROM ExerciseSetsTbl WHERE WorkoutExerciseId = @WorkoutExerciseId";

            command.Parameters.Add("@WorkoutExerciseId", SqlDbType.Int).Value =
                workoutExerciseId;

            return new ExerciseSetsList(base.Select());
        }
    }
}