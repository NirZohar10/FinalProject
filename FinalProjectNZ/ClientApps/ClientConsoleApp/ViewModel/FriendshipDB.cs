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
    public class FriendshipDB : BaseDB
    {
        protected override BaseEntity NewEntity()
        {
            return new Friendship();
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Friendship friendship = entity as Friendship;

            friendship.Id = (int)reader["Id"];

            friendship.Sender = new UserDB()
                .SelectById((int)reader["SenderId"]);

            friendship.Receiver = new UserDB()
                .SelectById((int)reader["ReceiverId"]);

            friendship.Status = reader["Status"].ToString();

            friendship.RequestDate = (DateTime)reader["RequestDate"];

            return friendship;
        }

        public FriendshipsList SelectAll()
        {
            command.CommandText =
                "SELECT * FROM FriendshipsTbl";

            return new FriendshipsList(base.Select());
        }

        public Friendship SelectById(int id)
        {
            command.CommandText =
                "SELECT * FROM FriendshipsTbl WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", id);

            return new FriendshipsList(base.Select())
                .FirstOrDefault();
        }

        public FriendshipsList SelectByUser(int userId)
        {
            command.CommandText =
                "SELECT * FROM FriendshipsTbl " +
                "WHERE SenderId = @UserId OR ReceiverId = @UserId";

            command.Parameters.AddWithValue("@UserId", userId);

            return new FriendshipsList(base.Select());
        }

        public FriendshipsList SelectAccepted(int userId)
        {
            command.CommandText =
                "SELECT * FROM FriendshipsTbl " +
                "WHERE Status = 'Accepted' " +
                "AND (SenderId = @UserId OR ReceiverId = @UserId)";

            command.Parameters.AddWithValue("@UserId", userId);

            return new FriendshipsList(base.Select());
        }

        public FriendshipsList SelectPendingReceived(int userId)
        {
            command.CommandText =
                "SELECT * FROM FriendshipsTbl " +
                "WHERE ReceiverId = @UserId " +
                "AND Status = 'Pending'";

            command.Parameters.AddWithValue("@UserId", userId);

            return new FriendshipsList(base.Select());
        }

        public Friendship SelectBetween(int userId1, int userId2)
        {
            command.CommandText =
                "SELECT * FROM FriendshipsTbl " +
                "WHERE (SenderId = @UserId1 AND ReceiverId = @UserId2) " +
                "OR (SenderId = @UserId2 AND ReceiverId = @UserId1)";

            command.Parameters.AddWithValue("@UserId1", userId1);
            command.Parameters.AddWithValue("@UserId2", userId2);

            return new FriendshipsList(base.Select())
                .FirstOrDefault();
        }

        protected override void CreateInsertSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            Friendship friendship = entity as Friendship;

            cmd.CommandText =
                "INSERT INTO FriendshipsTbl " +
                "(SenderId, ReceiverId, Status, RequestDate) " +
                "VALUES (@SenderId, @ReceiverId, @Status, @RequestDate)";

            cmd.Parameters.AddWithValue(
                "@SenderId", friendship.Sender.Id);

            cmd.Parameters.AddWithValue(
                "@ReceiverId", friendship.Receiver.Id);

            cmd.Parameters.AddWithValue(
                "@Status", friendship.Status);

            cmd.Parameters.AddWithValue(
                "@RequestDate", friendship.RequestDate);
        }

        protected override void CreateUpdateSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            Friendship friendship = entity as Friendship;

            cmd.CommandText =
                "UPDATE FriendshipsTbl SET Status = @Status " +
                "WHERE Id = @Id";

            cmd.Parameters.AddWithValue(
                "@Status", friendship.Status);

            cmd.Parameters.AddWithValue("@Id", friendship.Id);
        }

        protected override void CreateDeleteSQL(
            BaseEntity entity, SqlCommand cmd)
        {
            cmd.CommandText =
                "DELETE FROM FriendshipsTbl WHERE Id = @Id";

            cmd.Parameters.AddWithValue("@Id", entity.Id);
        }
        public async Task<FriendshipsList> SelectAllAsync()
        {
            command.CommandText = "SELECT * FROM FriendshipsTbl";

            return new FriendshipsList(await base.SelectAsync());
        }
    }
}