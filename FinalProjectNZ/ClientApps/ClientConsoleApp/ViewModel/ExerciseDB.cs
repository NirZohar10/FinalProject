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
            Exercise exercise = (Exercise)entity;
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
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            return new ExercisesList(base.Select()).FirstOrDefault();
        }

        public ExercisesList SelectByName(string name)
        {
            command.CommandText = "SELECT * FROM ExercisesTbl WHERE ExerciseName = @Name";
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
            return new ExercisesList(base.Select());
        }

        public ExercisesList SelectByMuscleGroup(string muscleGroup)
        {
            command.CommandText = "SELECT * FROM ExercisesTbl WHERE MuscleGroup = @MuscleGroup";
            command.Parameters.Add("@MuscleGroup", SqlDbType.NVarChar, 50).Value = muscleGroup;
            return new ExercisesList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Exercise exercise = (Exercise)entity;
            cmd.CommandText = "INSERT INTO ExercisesTbl (ExerciseName, MuscleGroup, Description, MediaUrl) " +
                "VALUES (@ExerciseName, @MuscleGroup, @Description, @MediaUrl)";
            AddParameter(cmd, "@ExerciseName", SqlDbType.NVarChar, exercise.ExerciseName, 100);
            AddParameter(cmd, "@MuscleGroup", SqlDbType.NVarChar, exercise.MuscleGroup, 50);
            AddParameter(cmd, "@Description", SqlDbType.NVarChar, exercise.Description, 1000);
            AddParameter(cmd, "@MediaUrl", SqlDbType.NVarChar, exercise.MediaUrl, 500);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Exercise exercise = (Exercise)entity;
            cmd.CommandText = "UPDATE ExercisesTbl SET " +
                "ExerciseName = @ExerciseName, " +
                "MuscleGroup = @MuscleGroup, " +
                "Description = @Description, " +
                "MediaUrl = @MediaUrl " +
                "WHERE Id = @Id";
            AddParameter(cmd, "@ExerciseName", SqlDbType.NVarChar, exercise.ExerciseName, 100);
            AddParameter(cmd, "@MuscleGroup", SqlDbType.NVarChar, exercise.MuscleGroup, 50);
            AddParameter(cmd, "@Description", SqlDbType.NVarChar, exercise.Description, 1000);
            AddParameter(cmd, "@MediaUrl", SqlDbType.NVarChar, exercise.MediaUrl, 500);
            AddParameter(cmd, "@Id", SqlDbType.Int, exercise.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM ExercisesTbl WHERE Id = @Id";
            AddParameter(cmd, "@Id", SqlDbType.Int, entity.Id);
        }
    }
}
