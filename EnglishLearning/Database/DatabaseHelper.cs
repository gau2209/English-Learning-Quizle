using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnglishLearning.Database
{

    public static class DatabaseHelper
    {
        private static readonly string _connectionString =
            @"Server=.\SQLEXPRESS;Database=EnglishLearningDb;Trusted_Connection=True;";

        public static SqlConnection GetConnection ()
        {
            return new SqlConnection(_connectionString);
        }
    }

}
