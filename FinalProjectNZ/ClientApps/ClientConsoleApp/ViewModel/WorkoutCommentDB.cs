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
    public class WorkoutCommentDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new WorkoutComment();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            WorkoutComment comment = entity as WorkoutComment;

            comment.Id = (int)reader["Id"];

            comment.User = new UserDB()
                .SelectById((int)reader["UserId"]);

            comment.WorkoutSession = new WorkoutSessionDB()
                .SelectById((int)reader["WorkoutSessionId"]);

            comment.CommentText = reader["CommentText"].ToString();

            comment.CreatedAt = (DateTime)reader["CreatedAt"];

            return comment;
        }

        public WorkoutCommentsList SelectAll()
        {
            command.CommandText =
                "SELECT * FROM WorkoutCommentsTbl";

            return new WorkoutCommentsList(base.Select());
        }

        public WorkoutComment SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM WorkoutCommentsTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new WorkoutCommentsList(base.Select())
                .FirstOrDefault();
        }

        public WorkoutCommentsList SelectBySession(int sessionId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutCommentsTbl " +
                "WHERE WorkoutSessionId = @SessionId " +
                "ORDER BY CreatedAt DESC";

            command.Parameters.AddWithValue("@SessionId", sessionId);

            return new WorkoutCommentsList(base.Select());
        }

        public WorkoutCommentsList SelectByUser(int userId)
        {
            command.CommandText =
                "SELECT * FROM WorkoutCommentsTbl " +
                "WHERE UserId = @UserId " +
                "ORDER BY CreatedAt DESC";

            command.Parameters.AddWithValue("@UserId", userId);

            return new WorkoutCommentsList(base.Select());
        }

        protected override void CreateInsertSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            WorkoutComment comment = entity as WorkoutComment;

            cmd.CommandText =
                "INSERT INTO WorkoutCommentsTbl " +
                "(UserId, WorkoutSessionId, CommentText, CreatedAt) " +
                "VALUES (@UserId, @WorkoutSessionId, " +
                "@CommentText, @CreatedAt)";

            cmd.Parameters.AddWithValue(
                "@UserId", comment.User.Id);

            cmd.Parameters.AddWithValue(
                "@WorkoutSessionId", comment.WorkoutSession.Id);

            cmd.Parameters.AddWithValue(
                "@CommentText", comment.CommentText);

            cmd.Parameters.AddWithValue(
                "@CreatedAt", comment.CreatedAt);
        }

        protected override void CreateUpdateSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            WorkoutComment comment = entity as WorkoutComment;

            cmd.CommandText =
                "UPDATE WorkoutCommentsTbl SET " +
                "CommentText = @CommentText WHERE Id = @Id";

            cmd.Parameters.AddWithValue(
                "@CommentText", comment.CommentText);

            cmd.Parameters.AddWithValue("@Id", comment.Id);
        }

        protected override void CreateDeleteSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM WorkoutCommentsTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<WorkoutCommentsList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM WorkoutCommentsTbl";

            return new WorkoutCommentsList(await base.SelectAsync());
        }
    }
}