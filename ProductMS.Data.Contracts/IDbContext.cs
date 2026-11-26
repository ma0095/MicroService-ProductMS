using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductMS.Data.Contracts
{
    public interface IDbContext
    {
        SqlDataReader Query(string connectionString, string query, Dictionary<string, object>? args = null);
        T ScalarQuery<T>(string connectionString, string query, Dictionary<string, object>? args = null);
        int ExecuteQuery(string connectionString, string query, Dictionary<string, object>? args = null);
        SqlDataReader StoredQuery(string connectionString, string query, Dictionary<string, object>? args = null);
        T StoredScalarQuery<T>(string connectionString, string query, Dictionary<string, object>? args = null);
        int StoredExecuteQuery(string connectionString, string query, Dictionary<string, object>? args = null);
    }
}
