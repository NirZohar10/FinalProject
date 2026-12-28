using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkoutCommentsList : List<WorkoutComment>
    {
        public WorkoutCommentsList() { }

        public WorkoutCommentsList(IEnumerable<WorkoutComment> list)
            : base(list) { }

        public WorkoutCommentsList(IEnumerable<BaseEntity> list)
            : base(list.Cast<WorkoutComment>().ToList()) { }

        public WorkoutCommentsList FilterBySession(int sessionId)
        {
            return new WorkoutCommentsList(
                this.Where(c => c.WorkoutSession.Id == sessionId));
        }

        public WorkoutCommentsList OrderByDate()
        {
            return new WorkoutCommentsList(
                this.OrderByDescending(c => c.CreatedAt));
        }
    }
}