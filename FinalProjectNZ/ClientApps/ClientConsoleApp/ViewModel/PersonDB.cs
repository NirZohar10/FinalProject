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
    public class PersonDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Person();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Person person = entity as Person;

            person.Id = (int)reader["Id"];
            person.FullName = reader["FullName"].ToString();
            person.Email = reader["Email"].ToString();

            return person;
        }

        public Person SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM PersonTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return base.Select().Cast<Person>().FirstOrDefault();
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            Person person = entity as Person;

            cmd.CommandText =
                "INSERT INTO PersonTbl (FullName, Email) " +
                "VALUES (@FullName, @Email)";

            cmd.Parameters.AddWithValue("@FullName", person.FullName);
            cmd.Parameters.AddWithValue("@Email", person.Email);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Person person = entity as Person;

            cmd.CommandText =
                "UPDATE PersonTbl SET FullName = @FullName, " +
                "Email = @Email WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@FullName", person.FullName);
            cmd.Parameters.AddWithValue("@Email", person.Email);
            cmd.Parameters.AddWithValue("@Id", person.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM PersonTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<Person> SelectByIdAsync(int id)
        {
            command.CommandText =
                "SELECT * FROM PersonTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            List<BaseEntity> list = await base.SelectAsync();

            return list.Cast<Person>().FirstOrDefault();
        }
    }
}