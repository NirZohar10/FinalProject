using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Model;

namespace ViewModel
{
    public delegate void CreateSql(BaseEntity entity, SqlCommand cmd);

    public class ChangeEntity
    {
        private BaseEntity entity;
        private CreateSql createSql;
        private bool returnsIdentity;

        public ChangeEntity(CreateSql createSql,
                            BaseEntity entity,
                            bool returnsIdentity = true)
        {
            this.createSql = createSql;
            this.entity = entity;
            this.returnsIdentity = returnsIdentity;
        }

        public BaseEntity Entity
        {
            get { return entity; }
            set { entity = value; }
        }

        public CreateSql CreateSql
        {
            get { return createSql; }
            set { createSql = value; }
        }

        public bool ReturnsIdentity
        {
            get { return returnsIdentity; }
            set { returnsIdentity = value; }
        }
    }
}