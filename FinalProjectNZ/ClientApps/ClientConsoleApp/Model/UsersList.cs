using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UsersList : List<User>
    {
        public UsersList() { }

        public UsersList(IEnumerable<User> list)
            : base(list) { }

        public UsersList(IEnumerable<BaseEntity> list)
            : base(list.Cast<User>().ToList()) { }


        public UsersList FilterByRole(string role)
        {
            return new UsersList(
                this.Where(u => u.Role == role));
        }


        public UsersList FilterByTrainer(int trainerId)
        {
            return new UsersList(
                this.Where(u => u.Person is Trainee &&
                                ((Trainee)u.Person).Trainer != null &&
                                ((Trainee)u.Person).Trainer.Id == trainerId));
        }


        public UsersList FilterByUserName(string userName)
        {
            return new UsersList(
                this.Where(u => u.UserName != null &&
                    u.UserName.IndexOf(
                        userName,
                        StringComparison.OrdinalIgnoreCase) >= 0));
        }


        public UsersList OrderByName()
        {
            return new UsersList(
                this.OrderBy(u => u.Person.FullName));
        }


        public UsersList OrderByUserName()
        {
            return new UsersList(
                this.OrderBy(u => u.UserName));
        }
    }
}