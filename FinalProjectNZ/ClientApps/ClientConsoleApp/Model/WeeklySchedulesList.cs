using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WeeklySchedulesList : List<WeeklySchedule>
    {
        public WeeklySchedulesList() { }

        public WeeklySchedulesList(IEnumerable<WeeklySchedule> list)
            : base(list) { }

        public WeeklySchedulesList(IEnumerable<BaseEntity> list)
            : base(list.Cast<WeeklySchedule>().ToList()) { }

        public WeeklySchedulesList FilterByTrainee(int traineeId)
        {
            return new WeeklySchedulesList(
                this.Where(s => s.Trainee != null &&
                                s.Trainee.Id == traineeId));
        }

        public WeeklySchedulesList FilterByDay(int day)
        {
            return new WeeklySchedulesList(
                this.Where(s => s.DayOfWeek == day));
        }

        public WeeklySchedulesList OrderByDay()
        {
            return new WeeklySchedulesList(
                this.OrderBy(s => s.DayOfWeek));
        }
    }
}
