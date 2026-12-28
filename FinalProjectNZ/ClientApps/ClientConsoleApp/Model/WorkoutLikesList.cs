using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkoutLikesList : List<WorkoutLike>
    {
        public WorkoutLikesList() { }

        public WorkoutLikesList(IEnumerable<WorkoutLike> list)
            : base(list) { }

        public WorkoutLikesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<WorkoutLike>().ToList()) { }

        public WorkoutLikesList FilterBySession(int sessionId)
        {
            return new WorkoutLikesList(
                this.Where(l => l.WorkoutSession.Id == sessionId));
        }

        public WorkoutLikesList FilterByUser(int userId)
        {
            return new WorkoutLikesList(
                this.Where(l => l.User.Id == userId));
        }
    }
}