using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User : Person
    {
        private string passwordHash;
        private string role;
        private User trainer;
        private string userName;

        public string UserName
        {
            get { return userName; }
            set { userName = value; }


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