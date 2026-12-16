using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Model;

namespace ViewModel
{
    public abstract class BaseDB
    {
        private string connectionString;

        protected SqlConnection connection;
        protected SqlCommand command;
        protected SqlDataReader reader;

        protected abstract BaseEntity NewEntity();

        protected abstract BaseEntity CreateModel(BaseEntity entity);

        public BaseDB()
        {
            connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=E:\NetServices12\FinalProject\FinalProjectNZ\ClientApps\ClientConsoleApp\App_Data\GymTrackerDB.mdf;Integrated Security=True;Connect Timeout=30;";

            connection = new SqlConnection(connectionString);
            command = new SqlCommand();
            command.Connection = connection;
        }

        protected List<BaseEntity> Select()
        {
            List<BaseEntity> list = new List<BaseEntity>();

            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BaseEntity entity = NewEntity();
                    list.Add(CreateModel(entity));
                }
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                    reader = null;
                }

                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }

                command.Parameters.Clear();
            }

            return list;
        }
    }
}