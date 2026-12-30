using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Trainee : Person
    {
        private Trainer trainer;

        public Trainer Trainer
        {
            get { return trainer; }
            set { trainer = value; }
        }
    }
}