using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User : BaseEntity
    {
        private Person person;
        private string userName;
        private string passwordHash;
        private string role;

        public Person Person
        {
            get { return person; }
            set { person = value; }
        }

        public int PersonId
        {
            get
            {
                if (person == null)
                    return 0;

                return person.Id;
            }
        }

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
    }
}