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
    public class TraineeDB : PersonDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Trainee();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Trainee trainee = base.CreateModel(entity) as Trainee;

            if (reader["TrainerId"] != DBNull.Value)
            {
                trainee.Trainer =
                    new TrainerDB().SelectById((int)reader["TrainerId"]);
            }

            return trainee;
        }

        public TraineesList SelectAll()
        {
            command.CommandText =
                "SELECT p.*, t.TrainerId FROM PersonTbl p " +
                "INNER JOIN TraineeTbl t ON p.Id = t.Id";

            return new TraineesList(base.Select());
        }

        public new Trainee SelectById(int id)
        {
            command.CommandText =
                "SELECT p.*, t.TrainerId FROM PersonTbl p " +
                "INNER JOIN TraineeTbl t ON p.Id = t.Id " +
                "WHERE t.Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new TraineesList(base.Select()).FirstOrDefault();
        }

        public TraineesList SelectByTrainer(int trainerId)
        {
            command.CommandText =
                "SELECT p.*, t.TrainerId FROM PersonTbl p " +
                "INNER JOIN TraineeTbl t ON p.Id = t.Id " +
                "WHERE t.TrainerId = @TrainerId";

            command.Parameters.AddWithValue("@TrainerId", trainerId);

            return new TraineesList(base.Select());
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

        public override void Update(BaseEntity entity)
        {
            CheckEntity(entity);

            if (entity.Id <= 0)
                throw new ArgumentException("Existing entity required.");

            updated.Add(new ChangeEntity(
                base.CreateUpdateSQL, entity, false));

            updated.Add(new ChangeEntity(
                this.CreateUpdateSQL, entity, false));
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
            Trainee trainee = entity as Trainee;

            cmd.CommandText =
                "INSERT INTO TraineeTbl (Id, TrainerId) " +
                "VALUES (@Id, @TrainerId)";

            cmd.Parameters.AddWithValue("@Id", trainee.Id);

            if (trainee.Trainer == null)
                cmd.Parameters.AddWithValue("@TrainerId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@TrainerId", trainee.Trainer.Id);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            Trainee trainee = entity as Trainee;

            cmd.CommandText =
                "UPDATE TraineeTbl SET TrainerId = @TrainerId " +
                "WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", trainee.Id);

            if (trainee.Trainer == null)
                cmd.Parameters.AddWithValue("@TrainerId", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@TrainerId", trainee.Trainer.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM TraineeTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<TraineesList> SelectAllAsync()
        {
            command.CommandText =
                "SELECT p.*, t.TrainerId FROM PersonTbl p " +
                "INNER JOIN TraineeTbl t ON p.Id = t.Id";

            return new TraineesList(await base.SelectAsync());
        }
    }
}