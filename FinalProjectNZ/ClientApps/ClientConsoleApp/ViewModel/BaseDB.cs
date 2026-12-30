using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Model;

namespace ViewModel
{
    public abstract class BaseDB
    {
        private static readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" +
            Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\App_Data\GymTrackerDB.mdf")) +
            ";Integrated Security=True;Connect Timeout=30;";

        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;

        protected static List<ChangeEntity> inserted =
            new List<ChangeEntity>();

        protected static List<ChangeEntity> updated =
            new List<ChangeEntity>();

        public BaseDB()
        {
            connection = new SqlConnection(connectionString);

            command = new SqlCommand();

            command.Connection = connection;
        }

        protected abstract BaseEntity NewEntity();

        protected abstract BaseEntity CreateModel(BaseEntity entity);

        protected abstract void CreateInsertSQL(BaseEntity entity, SqlCommand cmd);

        protected abstract void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd);

        protected abstract void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd);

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

        protected void CheckEntity(BaseEntity entity)
        {
            if (entity == null || entity.GetType() != NewEntity().GetType())
                throw new ArgumentException("Invalid entity type.");
        }

        public virtual void Insert(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id != 0)
                throw new ArgumentException("New entity required.");

            if (inserted.Any(item => Object.ReferenceEquals(item.Entity, entity)))
                throw new InvalidOperationException("Entity already queued.");

            inserted.Add(new ChangeEntity(
                this.CreateInsertSQL, entity, true));
        }

        public virtual void Update(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id <= 0)
                throw new ArgumentException("Existing entity required.");

            updated.Add(new ChangeEntity(
                this.CreateUpdateSQL, entity, false));
        }

        public virtual void Delete(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id <= 0)
                throw new ArgumentException("Existing entity required.");

            updated.Add(new ChangeEntity(
                this.CreateDeleteSQL, entity, false));
        }

        public static void ClearChanges()
        {
            inserted.Clear();
            updated.Clear();
        }

        public static int SaveChanges()
        {
            if (inserted.Count + updated.Count == 0)
                return 0;

            int recordsAffected = 0;

            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand();
            SqlTransaction trans = null;

            List<int> originalIds =
                inserted.Select(item => item.Entity.Id).ToList();

            try
            {
                cmd.Connection = con;

                con.Open();

                trans = con.BeginTransaction();

                cmd.Transaction = trans;

                foreach (ChangeEntity item in inserted)
                {
                    cmd.Parameters.Clear();

                    item.CreateSql(item.Entity, cmd);

                    if (item.ReturnsIdentity)
                    {
                        cmd.CommandText +=
                            "; SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        object scalar = cmd.ExecuteScalar();

                        if (scalar == null || scalar == DBNull.Value)
                            throw new InvalidOperationException(
                                "No new Id was returned.");

                        item.Entity.Id = Convert.ToInt32(scalar);

                        recordsAffected++;
                    }
                    else
                    {
                        int count = cmd.ExecuteNonQuery();

                        if (count != 1)
                            throw new InvalidOperationException("Insert failed.");

                        recordsAffected += count;
                    }
                }

                foreach (ChangeEntity item in updated)
                {
                    cmd.Parameters.Clear();

                    item.CreateSql(item.Entity, cmd);

                    int count = cmd.ExecuteNonQuery();

                    if (count != 1)
                        throw new InvalidOperationException(
                            "Update or delete failed.");

                    recordsAffected += count;
                }

                trans.Commit();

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
                    {
                        inserted[i].Entity.Id = originalIds[i];
                    }
                }

                throw;
            }
            finally
            {
                ClearChanges();

                if (trans != null)
                    trans.Dispose();

                cmd.Dispose();

                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Dispose();
            }
        }
        protected async Task<List<BaseEntity>> SelectAsync()
        {
            List<BaseEntity> list = new List<BaseEntity>();

            try
            {
                await connection.OpenAsync();

                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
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
        public static async Task<int> SaveChangesAsync()
        {
            if (inserted.Count + updated.Count == 0)
                return 0;

            int recordsAffected = 0;

            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand();
            SqlTransaction trans = null;

            List<int> originalIds =
                inserted.Select(item => item.Entity.Id).ToList();

            try
            {
                cmd.Connection = con;

                await con.OpenAsync();

                trans = con.BeginTransaction();

                cmd.Transaction = trans;

                foreach (ChangeEntity item in inserted)
                {
                    cmd.Parameters.Clear();

                    item.CreateSql(item.Entity, cmd);

                    if (item.ReturnsIdentity)
                    {
                        cmd.CommandText +=
                            "; SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        object scalar = await cmd.ExecuteScalarAsync();

                        if (scalar == null || scalar == DBNull.Value)
                            throw new InvalidOperationException(
                                "No new Id was returned.");

                        item.Entity.Id = Convert.ToInt32(scalar);

                        recordsAffected++;
                    }
                    else
                    {
                        int count = await cmd.ExecuteNonQueryAsync();

                        if (count != 1)
                            throw new InvalidOperationException("Insert failed.");

                        recordsAffected += count;
                    }
                }

                foreach (ChangeEntity item in updated)
                {
                    cmd.Parameters.Clear();

                    item.CreateSql(item.Entity, cmd);

                    int count = await cmd.ExecuteNonQueryAsync();

                    if (count != 1)
                        throw new InvalidOperationException(
                            "Update or delete failed.");

                    recordsAffected += count;
                }

                trans.Commit();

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
                    {
                        inserted[i].Entity.Id = originalIds[i];
                    }
                }

                throw;
            }
            finally
            {
                ClearChanges();

                if (trans != null)
                    trans.Dispose();

                cmd.Dispose();

                if (con.State == ConnectionState.Open)
                    con.Close();

                con.Dispose();
            }
        }
    }
}