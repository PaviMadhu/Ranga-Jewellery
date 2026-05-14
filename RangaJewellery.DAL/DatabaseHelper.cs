// RangaJewellery.DAL/DatabaseHelper.cs

using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace RangaJewellery.DAL
{
    public static class DatabaseHelper
    {
        private static string _connectionString = "";

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                    _connectionString = ConfigurationManager.ConnectionStrings["RangaJewellery"]?.ConnectionString
                        ?? "Server=.\\SQLEXPRESS;Database=RangaJewellery;Integrated Security=True;TrustServerCertificate=True;";
                return _connectionString;
            }
            set => _connectionString = value;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch { return false; }
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using var conn = GetConnection();
            using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd  = new SqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            var result = cmd.ExecuteScalar();
            return result == DBNull.Value ? null : result;
        }

        public static T? GetValue<T>(DataRow row, string column)
        {
            if (row[column] == DBNull.Value) return default;
            return (T)Convert.ChangeType(row[column], typeof(T));
        }

        public static T GetValueOrDefault<T>(DataRow row, string column, T defaultVal)
        {
            if (row[column] == DBNull.Value) return defaultVal;
            return (T)Convert.ChangeType(row[column], typeof(T));
        }
    }
}
