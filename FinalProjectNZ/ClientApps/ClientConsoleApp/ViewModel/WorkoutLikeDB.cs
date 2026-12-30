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
    public class WorkoutLikeDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new WorkoutLike();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            WorkoutLike like = entity as WorkoutLike;

            like.Id = (int)reader["Id"];
            like.User = new UserDB().SelectById((int)reader["UserId"]);

            like.WorkoutSession = new WorkoutSessionDB()
                .SelectById((int)reader["WorkoutSessionId"]);

            like.CreatedAt = (DateTime)reader["CreatedAt"];

            return like;
        }

        public WorkoutLikesList SelectAll()
        {
            command.CommandText = "SELECT * FROM WorkoutLikesTbl";

            return new WorkoutLikesList(base.Select());
        }

        public WorkoutLike SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM WorkoutLikesTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new WorkoutLikesList(base.Select()).FirstOrDefault();
        }

        public WorkoutLikesList SelectBySession(int sessionId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutLikesTbl " +
                "WHERE WorkoutSessionId = @SessionId";

            command.Parameters.AddWithValue("@SessionId", sessionId);

            return new WorkoutLikesList(base.Select());
        }

        public WorkoutLikesList SelectByUser(int userId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutLikesTbl WHERE UserId = @UserId";

            command.Parameters.AddWithValue("@UserId", userId);

            return new WorkoutLikesList(base.Select());
        }

        public WorkoutLike SelectByUserAndSession(int userId, int sessionId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutLikesTbl " +
                "WHERE UserId = @UserId AND WorkoutSessionId = @SessionId";

            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@SessionId", sessionId);

            return new WorkoutLikesList(base.Select()).FirstOrDefault();
        }

        protected override void CreateInsertSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutLike like = entity as WorkoutLike;

            cmd.CommandText =
                "INSERT INTO WorkoutLikesTbl " +
                "(UserId, WorkoutSessionId, CreatedAt) " +
                "VALUES (@UserId, @WorkoutSessionId, @CreatedAt)";

            cmd.Parameters.AddWithValue("@UserId", like.User.Id);
            cmd.Parameters.AddWithValue("@WorkoutSessionId", like.WorkoutSession.Id);
            cmd.Parameters.AddWithValue("@CreatedAt", like.CreatedAt);
        }

        protected override void CreateUpdateSQL(BaseEntity entity, SqlCommand cmd)
        {
            WorkoutLike like = entity as WorkoutLike;

            cmd.CommandText =
                "UPDATE WorkoutLikesTbl SET " +
                "CreatedAt = @CreatedAt WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@CreatedAt", like.CreatedAt);
            cmd.Parameters.AddWithValue("@Id", like.Id);
        }

        protected override void CreateDeleteSQL(BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM WorkoutLikesTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<WorkoutLikesList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM WorkoutLikesTbl";

            return new WorkoutLikesList(await base.SelectAsync());
        }
    }
}