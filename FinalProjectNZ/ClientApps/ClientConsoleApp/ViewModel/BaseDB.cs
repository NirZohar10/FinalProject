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
    public abstract class BaseDB
    {
        private string connectionString;

        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;

        protected List<ChangeEntity> inserted = new List<ChangeEntity>();
        protected List<ChangeEntity> updated = new List<ChangeEntity>();
        protected List<ChangeEntity> deleted = new List<ChangeEntity>();

        protected abstract BaseEntity NewEntity();
        protected abstract BaseEntity CreateModel(BaseEntity entity);

        protected abstract void CreateInsertSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd);
        protected abstract void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd);

        public BaseDB()
        {
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=E:\NetServices12\FinalProject\FinalProjectNZ\ClientApps\ClientConsoleApp\App_Data\GymTrackerDB.mdf;Integrated Security=True;Connect Timeout=30;";

            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }

        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();

            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader = null;
                }

                if (connection.State == ConnectionState.Open)
                    connection.Close();

                command.Parameters.Clear();
            }

            return list;
        }

        private void CheckEntity(BaseEntity entity)
        {
            if (entity == null || entity.GetType() != NewEntity().GetType())
                throw new ArgumentException("Invalid entity type.");
        }

        public virtual void Insert(BaseEntity entity)
        {
            CheckEntity(entity);
            if (entity.Id != 0)
                throw new ArgumentException("New entities must have Id = 0.");

            if (inserted.Any(item => Object.ReferenceEquals(item.Entity, entity)))
                throw new InvalidOperationException("Entity already queued for insert.");

            inserted.Add(new ChangeEntity(this.CreateInsertSQL, entity));
        }

        public virtual void Update(BaseEntity entity)
        {
            CheckEntity(entity);
            if (entity.Id <= 0)
                throw new ArgumentException("Update requires an existing Id.");

            updated.Add(new ChangeEntity(this.CreateUpdateSQL, entity));
        }

        public virtual void Delete(BaseEntity entity)
        {
            CheckEntity(entity);
            if (entity.Id <= 0)
                throw new ArgumentException("Delete requires an existing Id.");

            deleted.Add(new ChangeEntity(this.CreateDeleteSQL, entity));
        }

        // Use this to discard queued changes after a failed save.
        public void ClearChanges()
        {
            inserted.Clear();
            updated.Clear();
            deleted.Clear();
        }

        // Converts a nullable C# value into a SQL parameter.
        protected void AddParameter(SqlCommand cmd, string name,
            SqlDbType type, object value, int size = 0)
        {
            SqlParameter parameter;
            if (size > 0)
                parameter = cmd.Parameters.Add(name, type, size);
            else
                parameter = cmd.Parameters.Add(name, type);

            parameter.Value = value ?? DBNull.Value;
        }

        protected int RequiredId(BaseEntity entity)
        {
            if (entity == null || entity.Id <= 0)
                throw new ArgumentException("A referenced entity must already exist.");

            return entity.Id;
        }

        public int SaveChanges()
        {
            if (inserted.Count + updated.Count + deleted.Count == 0)
                return 0;

            int recordsAffected = 0;
            SqlTransaction trans = null;

            // Remember original IDs in case the transaction is rolled back.
            List<int> originalIds = inserted.Select(item => item.Entity.Id).ToList();

            try
            {
                connection.Open();
                trans = connection.BeginTransaction();
                command.Transaction = trans;

                foreach (ChangeEntity item in inserted)
                {
                    command.Parameters.Clear();
                    item.CreateSql(item.Entity, command);

                    // Identity must be returned in the SAME SQL batch as INSERT.
                    command.CommandText += "; SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    object scalar = command.ExecuteScalar();

                    if (scalar == null || scalar == DBNull.Value)
                        throw new InvalidOperationException("No new Id was returned.");

                    item.Entity.Id = Convert.ToInt32(scalar);
                    recordsAffected++;
                }

                foreach (ChangeEntity item in updated)
                {
                    command.Parameters.Clear();
                    item.CreateSql(item.Entity, command);

                    int count = command.ExecuteNonQuery();
                    if (count != 1)
                        throw new InvalidOperationException("Update did not affect one row.");

                    recordsAffected += count;
                }

                foreach (ChangeEntity item in deleted)
                {
                    command.Parameters.Clear();
                    item.CreateSql(item.Entity, command);

                    int count = command.ExecuteNonQuery();
                    if (count != 1)
                        throw new InvalidOperationException("Delete did not affect one row.");

                    recordsAffected += count;
                }

                trans.Commit();
                ClearChanges();
                return recordsAffected;
            }
            catch
            {
                try
                {
                    if (trans != null)
                        trans.Rollback();
                }
                finally
                {
                    for (int i = 0; i < originalIds.Count; i++)
                        inserted[i].Entity.Id = originalIds[i];
                }

                // Report the error instead of silently returning success.
                throw;
            }
            finally
            {
                command.Transaction = null;
                command.Parameters.Clear();

                if (trans != null)
                    trans.Dispose();

                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }
    }
}
