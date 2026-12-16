using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DisKlinigi.WinForms.Data
{
    internal static class Db
    {
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings =
                    ConfigurationManager.ConnectionStrings["DisKlinigiDB"];

                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new InvalidOperationException(
                        "App.config içinde 'DisKlinigiDB' bağlantı dizesi bulunamadı.");
                }

                return settings.ConnectionString;
            }
        }

        public static string DescribeConnection()
        {
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(ConnectionString);

            return builder.DataSource + "  /  " + builder.InitialCatalog;
        }

        public static DataTable Query(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = CreateCommand(connection, procedureName, parameters))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int Execute(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = CreateCommand(connection, procedureName, parameters))
            {
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public static object Scalar(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = CreateCommand(connection, procedureName, parameters))
            {
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        public static SqlParameter Param(string name, SqlDbType type, object value, int size = 0)
        {
            SqlParameter parameter = new SqlParameter(name, type);

            if (size > 0)
            {
                parameter.Size = size;
            }

            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        public static SqlParameter Int(string name, object value)
        {
            return Param(name, SqlDbType.Int, value);
        }

        public static SqlParameter Bit(string name, object value)
        {
            return Param(name, SqlDbType.Bit, value);
        }

        public static SqlParameter NVar(string name, string value, int size = 100)
        {
            return Param(name, SqlDbType.NVarChar, value, size);
        }

        public static SqlParameter OutputInt(string name)
        {
            return new SqlParameter(name, SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
        }

        private static SqlCommand CreateCommand(
            SqlConnection connection,
            string procedureName,
            SqlParameter[] parameters)
        {
            SqlCommand command = new SqlCommand(procedureName, connection);
            command.CommandType = CommandType.StoredProcedure;
            command.CommandTimeout = 60;

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return command;
        }
    }
}
