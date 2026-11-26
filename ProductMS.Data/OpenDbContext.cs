using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductMS.Data.Contracts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMS.Data
{
    public class OpenDbContext : IDbContext, IDisposable
    {
        private SqlConnection? connection;
        private SqlCommand? command;
        private SqlConnection Open(string connectionString)
        {
            connection = new SqlConnection(connectionString);
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            return connection;
        }
        ~OpenDbContext()
        {
            Dispose(true);
        }
        private void Close()
        {
            connection.Close();
        }
        public SqlDataReader Query(string connectionString, string query, Dictionary<string, object>? args = null)
        {
            command = new SqlCommand(query, Open(connectionString));
            args ??= new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> item in args)
            {
                _ = command.Parameters.AddWithValue(item.Key, item.Value);
            }
            return command.ExecuteReader();
        }
        public T ScalarQuery<T>(string connectionString, string query, Dictionary<string, object>? args = null)
        {
            command = new SqlCommand(query, Open(connectionString));
            args ??= new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> item in args)
            {
                _ = command.Parameters.AddWithValue(item.Key, item.Value);
            }
            return (T)command.ExecuteScalar();
        }
        public int ExecuteQuery(string connectionString, string query, Dictionary<string, object>? args = null)
        {
            command = new SqlCommand(query, Open(connectionString));
            args ??= new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> item in args)
            {
                _ = command.Parameters.AddWithValue(item.Key, item.Value);
            }
            return command.ExecuteNonQuery();
        }
        public SqlDataReader StoredQuery(string connectionString, string query, Dictionary<string, object>? args = null)
        {
            command = new SqlCommand(query, Open(connectionString))
            {
                CommandType = CommandType.StoredProcedure
            };
            args ??= new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> item in args)
            {
                _ = command.Parameters.AddWithValue(item.Key, item.Value);
            }
            return command.ExecuteReader();
        }
        public T StoredScalarQuery<T>(string connectionString, string query, Dictionary<string, object>? args = null)
        {
            command = new SqlCommand(query, Open(connectionString))
            {
                CommandType = CommandType.StoredProcedure
            };
            args ??= new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> item in args)
            {
                _ = command.Parameters.AddWithValue(item.Key, item.Value);
            }
            return (T)command.ExecuteScalar();
        }
        public int StoredExecuteQuery(string connectionString, string query, Dictionary<string, object>? args = null)
        {
            command = new SqlCommand(query, Open(connectionString))
            {
                CommandType = CommandType.StoredProcedure
            };
            args ??= new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> item in args)
            {
                _ = command.Parameters.AddWithValue(item.Key, item.Value);
            }
            return command.ExecuteNonQuery();
        }
        private bool disposedValue = false;
        public virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    connection?.Dispose();
                }
                //// TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
                //// TODO: set large fields to null.
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
