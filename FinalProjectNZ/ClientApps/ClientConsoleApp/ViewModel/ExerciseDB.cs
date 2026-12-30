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
    public class ExerciseDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Exercise();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Exercise exercise = entity as Exercise;
            exercise.Id = (int)reader["Id"];
            exercise.ExerciseName = reader["ExerciseName"].ToString();
            exercise.MuscleGroup = reader["MuscleGroup"].ToString();
            exercise.Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString();
            exercise.MediaUrl = reader["MediaUrl"] == DBNull.Value ? null : reader["MediaUrl"].ToString();
            return exercise;
        }

        // Read

        public ExercisesList SelectAll()
        {
            command.CommandText = "SELECT * FROM ExercisesTbl";
            return new ExercisesList(base.Select());
        }

        public Exercise SelectById(int id)
        {
            command.CommandText = "SELECT * FROM ExercisesTbl WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", id);
            return new ExercisesList(base.Select()).FirstOrDefault();
        }

        public ExercisesList SelectByName(string name)
        {
            command.CommandText = "SELECT * FROM ExercisesTbl WHERE ExerciseName = @Name";
            command.Parameters.AddWithValue("@Name", name);
            return new ExercisesList(base.Select());
        }

        public ExercisesList SelectByMuscleGroup(string muscleGroup)
        {
            command.CommandText = "SELECT * FROM ExercisesTbl WHERE MuscleGroup = @MuscleGroup";
            command.Parameters.AddWithValue("@MuscleGroup", muscleGroup);
            return new ExercisesList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Exercise exercise = entity as Exercise;
            cmd.CommandText = "INSERT INTO ExercisesTbl (ExerciseName, MuscleGroup, Description, MediaUrl) " +
                "VALUES (@ExerciseName, @MuscleGroup, @Description, @MediaUrl)";
            if (exercise.ExerciseName == null)
                cmd.Parameters.AddWithValue("@ExerciseName", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ExerciseName", exercise.ExerciseName);
            cmd.Parameters.AddWithValue("@MuscleGroup", exercise.MuscleGroup);
            if (exercise.Description == null)
                cmd.Parameters.AddWithValue("@Description", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Description", exercise.Description);
            if (exercise.MediaUrl == null)
                cmd.Parameters.AddWithValue("@MediaUrl", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@MediaUrl", exercise.MediaUrl);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Exercise exercise = entity as Exercise;
            cmd.CommandText = "UPDATE ExercisesTbl SET " +
                "ExerciseName = @ExerciseName, " +
                "MuscleGroup = @MuscleGroup, " +
                "Description = @Description, " +
                "MediaUrl = @MediaUrl " +
                "WHERE Id = @Id";
            if (exercise.ExerciseName == null)
                cmd.Parameters.AddWithValue("@ExerciseName", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ExerciseName", exercise.ExerciseName);
            cmd.Parameters.AddWithValue("@MuscleGroup", exercise.MuscleGroup);
            if (exercise.Description == null)
                cmd.Parameters.AddWithValue("@Description", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@Description", exercise.Description);
            if (exercise.MediaUrl == null)
                cmd.Parameters.AddWithValue("@MediaUrl", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@MediaUrl", exercise.MediaUrl);
            cmd.Parameters.AddWithValue("@Id", exercise.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM ExercisesTbl WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<ExercisesList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM ExercisesTbl";

            return new ExercisesList(await base.SelectAsync());
        }
    }
}
