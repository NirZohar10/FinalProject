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
    public class WorkoutExerciseDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new WorkoutExercise();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            WorkoutExercise workoutExercise = (WorkoutExercise)entity;

            workoutExercise.Id = (int)reader["Id"];

            WorkoutDB workoutDB = new WorkoutDB();
            ExerciseDB exerciseDB = new ExerciseDB();

            workoutExercise.Workout =
                workoutDB.SelectById((int)reader["WorkoutId"]);

            workoutExercise.Exercise =
                exerciseDB.SelectById((int)reader["ExerciseId"]);

            workoutExercise.OrderIndex = (int)reader["OrderIndex"];
            workoutExercise.TargetSetsCount = (int)reader["TargetSetsCount"];

            return workoutExercise;
        }

        public WorkoutExercisesList SelectAll()
        {
            command.CommandText = "SELECT * FROM WorkoutExercisesTbl";

            return new WorkoutExercisesList(base.Select());
        }

        public WorkoutExercise SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM WorkoutExercisesTbl WHERE Id = @Id";

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return new WorkoutExercisesList(base.Select()).FirstOrDefault();
        }

        public WorkoutExercisesList SelectByWorkout(int workoutId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutExercisesTbl WHERE WorkoutId = @WorkoutId ORDER BY OrderIndex";

            command.Parameters.Add("@WorkoutId", SqlDbType.Int).Value = workoutId;

            return new WorkoutExercisesList(base.Select());
        }

        public WorkoutExercisesList SelectByExercise(int exerciseId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutExercisesTbl WHERE ExerciseId = @ExerciseId";

            command.Parameters.Add("@ExerciseId", SqlDbType.Int).Value = exerciseId;

            return new WorkoutExercisesList(base.Select());
        }
    }
}