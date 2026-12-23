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
    public class UserDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new User();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User user = (User)entity;
            user.Id = (int)reader["Id"];
            user.FullName = reader["FullName"].ToString();
            user.Email = reader["Email"].ToString();
            user.PasswordHash = reader["PasswordHash"].ToString();
            user.Role = reader["Role"].ToString();

            if (reader["TrainerId"] != DBNull.Value)
            {
                int trainerId = (int)reader["TrainerId"];
                if (user.Role == "Trainee" && trainerId != user.Id)
                    user.Trainer = new UserDB().SelectTrainerById(trainerId);
            }
            return user;
        }

        // Read

        public UsersList SelectAll()
        {
            command.CommandText = "SELECT * FROM UsersTbl";
            return new UsersList(base.Select());
        }

        public User SelectById(int id)
        {
            command.CommandText = "SELECT * FROM UsersTbl WHERE Id = @Id";
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            return new UsersList(base.Select()).FirstOrDefault();
        }

        public User SelectTrainerById(int id)
        {
            command.CommandText = "SELECT * FROM UsersTbl WHERE Id = @Id AND Role = 'Trainer'";
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            return new UsersList(base.Select()).FirstOrDefault();
        }

        public UsersList SelectByName(string name)
        {
            command.CommandText = "SELECT * FROM UsersTbl WHERE FullName = @Name";
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
            return new UsersList(base.Select());
        }

        public User SelectByEmail(string email)
        {
            command.CommandText = "SELECT * FROM UsersTbl WHERE Email = @Email";
            command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
            return new UsersList(base.Select()).FirstOrDefault();
        }

        public UsersList SelectByRole(string role)
        {
            command.CommandText = "SELECT * FROM UsersTbl WHERE Role = @Role";
            command.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = role;
            return new UsersList(base.Select());
        }

        public UsersList SelectByTrainer(int trainerId)
        {
            command.CommandText = "SELECT * FROM UsersTbl WHERE TrainerId = @TrainerId";
            command.Parameters.Add("@TrainerId", SqlDbType.Int).Value = trainerId;
            return new UsersList(base.Select());
        }

        // Create, Update and Delete: build parameterized commands.

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            User user = (User)entity;
            cmd.CommandText = "INSERT INTO UsersTbl (FullName, Email, PasswordHash, Role, TrainerId) " +
                "VALUES (@FullName, @Email, @PasswordHash, @Role, @TrainerId)";
            AddParameter(cmd, "@FullName", SqlDbType.NVarChar, user.FullName, 100);
            AddParameter(cmd, "@Email", SqlDbType.NVarChar, user.Email, 100);
            AddParameter(cmd, "@PasswordHash", SqlDbType.NVarChar, user.PasswordHash, 255);
            AddParameter(cmd, "@Role", SqlDbType.NVarChar, user.Role, 20);
            AddParameter(cmd, "@TrainerId", SqlDbType.Int, user.Trainer == null ? (object)DBNull.Value : RequiredId(user.Trainer));
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            User user = (User)entity;
            cmd.CommandText = "UPDATE UsersTbl SET " +
                "FullName = @FullName, " +
                "Email = @Email, " +
                "PasswordHash = @PasswordHash, " +
                "Role = @Role, " +
                "TrainerId = @TrainerId " +
                "WHERE Id = @Id";
            AddParameter(cmd, "@FullName", SqlDbType.NVarChar, user.FullName, 100);
            AddParameter(cmd, "@Email", SqlDbType.NVarChar, user.Email, 100);
            AddParameter(cmd, "@PasswordHash", SqlDbType.NVarChar, user.PasswordHash, 255);
            AddParameter(cmd, "@Role", SqlDbType.NVarChar, user.Role, 20);
            AddParameter(cmd, "@TrainerId", SqlDbType.Int, user.Trainer == null ? (object)DBNull.Value : RequiredId(user.Trainer));
            AddParameter(cmd, "@Id", SqlDbType.Int, user.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText = "DELETE FROM UsersTbl WHERE Id = @Id";
            AddParameter(cmd, "@Id", SqlDbType.Int, entity.Id);
        }
    }
}
