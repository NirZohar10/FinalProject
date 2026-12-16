using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User : BaseEntity
    {
        private string fullName;
        private string email;
        private string passwordHash;
        private string role;
        private User trainer;

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string PasswordHash
        {
            get { return passwordHash; }
            set { passwordHash = value; }
        }

        public string Role
        {
            get { return role; }
            set { role = value; }
        }

        public User Trainer
        {
            get { return trainer; }
            set { trainer = value; }
        }
    }
}
