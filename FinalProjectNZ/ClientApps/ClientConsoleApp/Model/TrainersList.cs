using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class TrainersList : List<Trainer>
    {
        public TrainersList() { }

        public TrainersList(IEnumerable<Trainer> list)
            : base(list) { }

        public TrainersList(IEnumerable<BaseEntity> list)
            : base(list.Cast<Trainer>().ToList()) { }
    }
}