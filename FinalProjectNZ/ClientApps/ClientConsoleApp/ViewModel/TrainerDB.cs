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
    public class TrainerDB : PersonDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Trainer();
        }

        public TrainersList SelectAll()
        {
            command.CommandText =
                "SELECT p.* FROM PersonTbl p " +
                "INNER JOIN TrainerTbl t ON p.Id = t.Id";

            return new TrainersList(base.Select());
        }

        public new Trainer SelectById(int id)
        {
            command.CommandText =
                "SELECT p.* FROM PersonTbl p " +
                "INNER JOIN TrainerTbl t ON p.Id = t.Id " +
                "WHERE t.Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new TrainersList(base.Select()).FirstOrDefault();
        }

        public override void Insert(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id != 0)
                throw new ArgumentException("New entity required.");

            if (inserted.Any(item => Object.ReferenceEquals(item.Entity, entity)))
                throw new InvalidOperationException("Entity already queued.");

            inserted.Add(new ChangeEntity(
                base.CreateInsertSQL, entity, true));

            inserted.Add(new ChangeEntity(
                this.CreateInsertSQL, entity, false));
        }

        public override void Delete(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id <= 0)
                throw new ArgumentException("Existing entity required.");

            updated.Add(new ChangeEntity(
                this.CreateDeleteSQL, entity, false));

            updated.Add(new ChangeEntity(
                base.CreateDeleteSQL, entity, false));
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "INSERT INTO TrainerTbl (Id) VALUES (@Id)";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM TrainerTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<TrainersList> SelectAllAsync()
        {
            command.CommandText =
                "SELECT p.* FROM PersonTbl p " +
                "INNER JOIN TrainerTbl t ON p.Id = t.Id";

            return new TrainersList(await base.SelectAsync());
        }
    }
}