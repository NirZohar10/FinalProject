using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Friendship : BaseEntity
    {
        private User sender;
        private User receiver;
        private string status;
        private DateTime requestDate;

        public User Sender
        {
            get { return sender; }
            set { sender = value; }
        }

        public User Receiver
        {
            get { return receiver; }
            set { receiver = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public DateTime RequestDate
        {
            get { return requestDate; }
            set { requestDate = value; }
        }
    }
}