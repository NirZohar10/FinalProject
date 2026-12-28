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
    public class UserDB : PersonDB
    {
        protected override BaseEntity NewEntity()
        {
            return new User();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User user = base.CreateModel(entity) as User;

            user.UserName = reader["UserName"].ToString();
            user.PasswordHash = reader["PasswordHash"].ToString();
            user.Role = reader["Role"].ToString();

            if (reader["TrainerId"] != DBNull.Value)
            {
                int trainerId = (int)reader["TrainerId"];

                if (user.Role == "Trainee" &&
                    trainerId != user.Id)
                {
                    user.Trainer = new UserDB()
                        .SelectTrainerById(trainerId);
                }
            }

            return user;
        }


        // SELECT


        public UsersList SelectAll()
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id";

            return new UsersList(base.Select());
        }


        public User SelectById(int id)
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id " +
                "WHERE u.Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new UsersList(base.Select())
                .FirstOrDefault();
        }


        public User SelectTrainerById(int id)
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id " +
                "WHERE u.Id = @Id AND u.Role = 'Trainer'";

            command.Parameters.AddWithValue("@Id", id);

            return new UsersList(base.Select())
                .FirstOrDefault();
        }


        public UsersList SelectByName(string name)
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id " +
                "WHERE p.FullName = @Name";

            command.Parameters.AddWithValue("@Name", name);

            return new UsersList(base.Select());
        }


        public User SelectByUserName(string userName)
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id " +
                "WHERE u.UserName = @UserName";

            command.Parameters.AddWithValue(
                "@UserName", userName);

            return new UsersList(base.Select())
                .FirstOrDefault();
        }


        public UsersList SearchByUserName(string userName)
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id " +
                "WHERE u.UserName LIKE @UserName " +
                "ORDER BY u.UserName";

            command.Parameters.AddWithValue(
                "@UserName", "%" + userName + "%");

            return new UsersList(base.Select());
        }


        public User SelectByEmail(string email)
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id " +
                "WHERE p.Email = @Email";

            command.Parameters.AddWithValue("@Email", email);

            return new UsersList(base.Select())
                .FirstOrDefault();
        }


        public UsersList SelectByRole(string role)
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id " +
                "WHERE u.Role = @Role";

            command.Parameters.AddWithValue("@Role", role);

            return new UsersList(base.Select());
        }


        public UsersList SelectByTrainer(int trainerId)
        {
            command.CommandText =
                "SELECT p.Id, p.FullName, p.Email, " +
                "u.UserName, u.PasswordHash, u.Role, u.TrainerId " +
                "FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.Id = p.Id " +
                "WHERE u.TrainerId = @TrainerId";

            command.Parameters.AddWithValue(
                "@TrainerId", trainerId);

            return new UsersList(base.Select());
        }


        // INSERT


        public override void Insert(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id != 0)
            {
                throw new ArgumentException(
                    "New entities must have Id = 0.");
            }

            if (inserted.Any(
                item => Object.ReferenceEquals(item.Entity, entity)))
            {
                throw new InvalidOperationException(
                    "Entity already queued for insert.");
            }

            inserted.Add(
                new ChangeEntity(base.CreateInsertSQL, entity));

            inserted.Add(
                new ChangeEntity(this.CreateInsertSQL, entity));
        }


        protected override void CreateInsertSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            User user = entity as User;

            cmd.CommandText =
                "INSERT INTO UsersTbl " +
                "(Id, UserName, PasswordHash, Role, TrainerId) " +
                "VALUES (@Id, @UserName, @PasswordHash, " +
                "@Role, @TrainerId)";

            cmd.Parameters.AddWithValue("@Id", user.Id);

            cmd.Parameters.AddWithValue(
                "@UserName", user.UserName);

            cmd.Parameters.AddWithValue(
                "@PasswordHash", user.PasswordHash);

            cmd.Parameters.AddWithValue("@Role", user.Role);

            if (user.Trainer == null)
            {
                cmd.Parameters.AddWithValue(
                    "@TrainerId", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue(
                    "@TrainerId", user.Trainer.Id);
            }
        }


        // UPDATE


        public override void Update(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id <= 0)
            {
                throw new ArgumentException(
                    "Update requires an existing Id.");
            }

            updated.Add(
                new ChangeEntity(base.CreateUpdateSQL, entity));

            updated.Add(
                new ChangeEntity(this.CreateUpdateSQL, entity));
        }


        protected override void CreateUpdateSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            User user = entity as User;

            cmd.CommandText =
                "UPDATE UsersTbl SET " +
                "UserName = @UserName, " +
                "PasswordHash = @PasswordHash, " +
                "Role = @Role, " +
                "TrainerId = @TrainerId " +
                "WHERE Id = @Id";

            cmd.Parameters.AddWithValue(
                "@UserName", user.UserName);

            cmd.Parameters.AddWithValue(
                "@PasswordHash", user.PasswordHash);

            cmd.Parameters.AddWithValue("@Role", user.Role);

            cmd.Parameters.AddWithValue("@Id", user.Id);

            if (user.Trainer == null)
            {
                cmd.Parameters.AddWithValue(
                    "@TrainerId", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue(
                    "@TrainerId", user.Trainer.Id);
            }
        }


        // DELETE


        public override void Delete(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id <= 0)
            {
                throw new ArgumentException(
                    "Delete requires an existing Id.");
            }

            deleted.Add(
                new ChangeEntity(this.CreateDeleteSQL, entity));

            deleted.Add(
                new ChangeEntity(base.CreateDeleteSQL, entity));
        }


        protected override void CreateDeleteSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM UsersTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
    }
}