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
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            return new WorkoutExercisesList(base.Select()).FirstOrDefault();
        }

        public WorkoutExercisesList SelectByWorkout(int workoutId)
        {
            command.CommandText = "SELECT * FROM WorkoutExercisesTbl WHERE WorkoutId = @WorkoutId ORDER BY OrderIndex";
            command.Parameters.Add("@WorkoutId", SqlDbType.Int).Value = workoutId;
            return new WorkoutExercisesList(base.Select());
        }

        public WorkoutExercisesList SelectByExercise(int exerciseId)
        {
            command.CommandText = "SELECT * FROM WorkoutExercisesTbl WHERE ExerciseId = @ExerciseId";
            command.Parameters.Add("@ExerciseId", SqlDbType.Int).Value = exerciseId;
            return new WorkoutExercisesList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutExercise workoutExercise = (WorkoutExercise)entity;
            cmd.CommandText = "INSERT INTO WorkoutExercisesTbl (WorkoutId, ExerciseId, OrderIndex, TargetSetsCount) " +
                "VALUES (@WorkoutId, @ExerciseId, @OrderIndex, @TargetSetsCount)";
            AddParameter(cmd, "@WorkoutId", SqlDbType.Int, RequiredId(workoutExercise.Workout));
            AddParameter(cmd, "@ExerciseId", SqlDbType.Int, RequiredId(workoutExercise.Exercise));
            AddParameter(cmd, "@OrderIndex", SqlDbType.Int, workoutExercise.OrderIndex);
            AddParameter(cmd, "@TargetSetsCount", SqlDbType.Int, workoutExercise.TargetSetsCount);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutExercise workoutExercise = (WorkoutExercise)entity;
            cmd.CommandText = "UPDATE WorkoutExercisesTbl SET " +
                "WorkoutId = @WorkoutId, " +
                "ExerciseId = @ExerciseId, " +
                "OrderIndex = @OrderIndex, " +
                "TargetSetsCount = @TargetSetsCount " +
                "WHERE Id = @Id";
            AddParameter(cmd, "@WorkoutId", SqlDbType.Int, RequiredId(workoutExercise.Workout));
            AddParameter(cmd, "@ExerciseId", SqlDbType.Int, RequiredId(workoutExercise.Exercise));
            AddParameter(cmd, "@OrderIndex", SqlDbType.Int, workoutExercise.OrderIndex);
            AddParameter(cmd, "@TargetSetsCount", SqlDbType.Int, workoutExercise.TargetSetsCount);
            AddParameter(cmd, "@Id", SqlDbType.Int, workoutExercise.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM WorkoutExercisesTbl WHERE Id = @Id";
            AddParameter(cmd, "@Id", SqlDbType.Int, entity.Id);
        }
    }
}
