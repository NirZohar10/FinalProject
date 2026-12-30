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
            User user = entity as User;

            user.Id = (int)reader["Id"];
            user.UserName = reader["UserName"].ToString();
            user.PasswordHash = reader["PasswordHash"].ToString();
            user.Role = reader["Role"].ToString();

            int personId = (int)reader["PersonId"];

            if (user.Role == "Trainer")
                user.Person = new TrainerDB().SelectById(personId);

            else if (user.Role == "Trainee")
                user.Person = new TraineeDB().SelectById(personId);

            else
                user.Person = new PersonDB().SelectById(personId);

            return user;
        }

        public UsersList SelectAll()
        {
            command.CommandText =
                "SELECT * FROM UsersTbl";

            return new UsersList(base.Select());
        }

        public User SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM UsersTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new UsersList(base.Select()).FirstOrDefault();
        }

        public User SelectByPersonId(int personId)
        {
            command.CommandText =
                "SELECT * FROM UsersTbl WHERE PersonId = @PersonId";

            command.Parameters.AddWithValue("@PersonId", personId);

            return new UsersList(base.Select()).FirstOrDefault();
        }

        public User SelectByUserName(string userName)
        {
            command.CommandText =
                "SELECT * FROM UsersTbl WHERE UserName = @UserName";

            command.Parameters.AddWithValue("@UserName", userName);

            return new UsersList(base.Select()).FirstOrDefault();
        }

        public UsersList SearchByUserName(string userName)
        {
            command.CommandText =
                "SELECT * FROM UsersTbl WHERE UserName LIKE @UserName";

            command.Parameters.AddWithValue(
                "@UserName", "%" + userName + "%");

            return new UsersList(base.Select());
        }

        public UsersList SelectByName(string name)
        {
            command.CommandText =
                "SELECT u.* FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.PersonId = p.Id " +
                "WHERE p.FullName = @Name";

            command.Parameters.AddWithValue("@Name", name);

            return new UsersList(base.Select());
        }

        public User SelectByEmail(string email)
        {
            command.CommandText =
                "SELECT u.* FROM UsersTbl u " +
                "INNER JOIN PersonTbl p ON u.PersonId = p.Id " +
                "WHERE p.Email = @Email";

            command.Parameters.AddWithValue("@Email", email);

            return new UsersList(base.Select()).FirstOrDefault();
        }

        public UsersList SelectByRole(string role)
        {
            command.CommandText =
                "SELECT * FROM UsersTbl WHERE Role = @Role";

            command.Parameters.AddWithValue("@Role", role);

            return new UsersList(base.Select());
        }

        public User SelectTrainerById(int id)
        {
            command.CommandText =
                "SELECT * FROM UsersTbl " +
                "WHERE Id = @Id AND Role = 'Trainer'";

            command.Parameters.AddWithValue("@Id", id);

            return new UsersList(base.Select()).FirstOrDefault();
        }

        public UsersList SelectByTrainer(int trainerId)
        {
            command.CommandText =
                "SELECT u.* FROM UsersTbl u " +
                "INNER JOIN TraineeTbl t ON u.PersonId = t.Id " +
                "WHERE t.TrainerId = @TrainerId " +
                "AND u.Role = 'Trainee'";

            command.Parameters.AddWithValue("@TrainerId", trainerId);

            return new UsersList(base.Select());
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            User user = entity as User;

            if (user.Person == null || user.Person.Id <= 0)
                throw new ArgumentException("Existing person required.");

            cmd.CommandText =
                "INSERT INTO UsersTbl " +
                "(PersonId, UserName, PasswordHash, Role) " +
                "VALUES (@PersonId, @UserName, @PasswordHash, @Role)";

            cmd.Parameters.AddWithValue("@PersonId", user.PersonId);
            cmd.Parameters.AddWithValue("@UserName", user.UserName);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Role", user.Role);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            User user = entity as User;

            if (user.Person == null || user.Person.Id <= 0)
                throw new ArgumentException("Existing person required.");

            cmd.CommandText =
                "UPDATE UsersTbl SET " +
                "PersonId = @PersonId, " +
                "UserName = @UserName, " +
                "PasswordHash = @PasswordHash, " +
                "Role = @Role " +
                "WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@PersonId", user.PersonId);
            cmd.Parameters.AddWithValue("@UserName", user.UserName);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@Id", user.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM UsersTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<UsersList> SelectAllAsync()
        {
            command.CommandText =
                "SELECT * FROM UsersTbl";

            return new UsersList(await base.SelectAsync());
        }
        public async Task<User> SelectByIdAsync(int id)
        {
            command.CommandText =
                "SELECT * FROM UsersTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new UsersList(await base.SelectAsync()).FirstOrDefault();
        }
    }
}