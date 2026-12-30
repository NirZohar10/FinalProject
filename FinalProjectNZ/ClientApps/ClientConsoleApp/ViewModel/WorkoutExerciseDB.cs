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
            WorkoutExercise workoutExercise = entity as WorkoutExercise;
            workoutExercise.Id = (int)reader["Id"];
            workoutExercise.Workout = new WorkoutDB().SelectById((int)reader["WorkoutId"]);
            workoutExercise.Exercise = new ExerciseDB().SelectById((int)reader["ExerciseId"]);
            workoutExercise.OrderIndex = (int)reader["OrderIndex"];
            workoutExercise.TargetSetsCount = (int)reader["TargetSetsCount"];
            return workoutExercise;
        }

        // Read

        public WorkoutExercisesList SelectAll()
        {
            command.CommandText = "SELECT * FROM WorkoutExercisesTbl";
            return new WorkoutExercisesList(base.Select());
        }

        public WorkoutExercise SelectById(int id)
        {
            command.CommandText = "SELECT * FROM WorkoutExercisesTbl WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id);
            return new WorkoutExercisesList(base.Select()).FirstOrDefault();
        }

        public WorkoutExercisesList SelectByWorkout(int workoutId)
        {
            command.CommandText = "SELECT * FROM WorkoutExercisesTbl WHERE WorkoutId = @WorkoutId ORDER BY OrderIndex";
            command.Parameters.AddWithValue("@WorkoutId", workoutId);
            return new WorkoutExercisesList(base.Select());
        }

        public WorkoutExercisesList SelectByExercise(int exerciseId)
        {
            command.CommandText = "SELECT * FROM WorkoutExercisesTbl WHERE ExerciseId = @ExerciseId";
            command.Parameters.AddWithValue("@ExerciseId", exerciseId);
            return new WorkoutExercisesList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutExercise workoutExercise = entity as WorkoutExercise;
            cmd.CommandText = "INSERT INTO WorkoutExercisesTbl (WorkoutId, ExerciseId, OrderIndex, TargetSetsCount) " +
                "VALUES (@WorkoutId, @ExerciseId, @OrderIndex, @TargetSetsCount)";
            cmd.Parameters.AddWithValue("@WorkoutId", workoutExercise.Workout.Id);
            cmd.Parameters.AddWithValue("@ExerciseId", workoutExercise.Exercise.Id);
            cmd.Parameters.AddWithValue("@OrderIndex", workoutExercise.OrderIndex);
            cmd.Parameters.AddWithValue("@TargetSetsCount", workoutExercise.TargetSetsCount);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutExercise workoutExercise = entity as WorkoutExercise;
            cmd.CommandText = "UPDATE WorkoutExercisesTbl SET " +
                "WorkoutId = @WorkoutId, " +
                "ExerciseId = @ExerciseId, " +
                "OrderIndex = @OrderIndex, " +
                "TargetSetsCount = @TargetSetsCount " +
                "WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@WorkoutId", workoutExercise.Workout.Id);
            cmd.Parameters.AddWithValue("@ExerciseId", workoutExercise.Exercise.Id);
            cmd.Parameters.AddWithValue("@OrderIndex", workoutExercise.OrderIndex);
            cmd.Parameters.AddWithValue("@TargetSetsCount", workoutExercise.TargetSetsCount);
            cmd.Parameters.AddWithValue("@Id", workoutExercise.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM WorkoutExercisesTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<WorkoutExercisesList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM WorkoutExercisesTbl";

            return new WorkoutExercisesList(await base.SelectAsync());
        }
    }
}
