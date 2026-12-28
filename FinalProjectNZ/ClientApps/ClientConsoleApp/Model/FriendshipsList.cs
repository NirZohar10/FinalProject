using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class FriendshipsList : List<Friendship>
    {
        public FriendshipsList() { }

        public FriendshipsList(IEnumerable<Friendship> list)
            : base(list) { }

        public FriendshipsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Friendship>().ToList()) { }

        public FriendshipsList FilterByStatus(string status)
        {
            return new FriendshipsList(
                this.Where(f => f.Status == status));
        }

        public FriendshipsList FilterByUser(int userId)
        {
            return new FriendshipsList(
                this.Where(f => f.Sender.Id == userId ||
                                f.Receiver.Id == userId));
        }
    }
}