using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

/// <summary>
/// Summary description for SqlHelperParameterCache
/// </summary>
/// 
namespace DataTier
{
    public sealed class SqlHelperParameterCache
    {
        private static Hashtable paramCache = Hashtable.Synchronized(new Hashtable());
        public SqlHelperParameterCache()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        private static SqlParameter[] DiscoverSpParameterSet(SqlConnection connection, string spName, bool includeReturnValueParameter)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            SqlCommand command = new SqlCommand(spName, connection);
            command.CommandType = CommandType.StoredProcedure;
            connection.Open();
            SqlCommandBuilder.DeriveParameters(command);
            connection.Close();
            if (!includeReturnValueParameter)
                command.Parameters.RemoveAt(0);
            SqlParameter[] array = new SqlParameter[command.Parameters.Count];
            command.Parameters.CopyTo(array, 0);
            foreach (DbParameter dbParameter in array)
                dbParameter.Value = (object)DBNull.Value;
            return array;
        }

        private static SqlParameter[] CloneParameters(SqlParameter[] originalParameters)
        {
            SqlParameter[] sqlParameterArray = new SqlParameter[originalParameters.Length];
            int index = 0;
            for (int length = originalParameters.Length; index < length; ++index)
                sqlParameterArray[index] = (SqlParameter)((ICloneable)originalParameters[index]).Clone();
            return sqlParameterArray;
        }

        public static void CacheParameterSet(string connectionString, string commandText, params SqlParameter[] commandParameters)
        {
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (commandText == null || commandText.Length == 0)
                throw new ArgumentNullException("commandText");
            string str = connectionString + ":" + commandText;
            SqlHelperParameterCache.paramCache[(object)str] = (object)commandParameters;
        }

        public static SqlParameter[] GetCachedParameterSet(string connectionString, string commandText)
        {
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (commandText == null || commandText.Length == 0)
                throw new ArgumentNullException("commandText");
            string str = connectionString + ":" + commandText;
            SqlParameter[] originalParameters = SqlHelperParameterCache.paramCache[(object)str] as SqlParameter[];
            if (originalParameters == null)
                return (SqlParameter[])null;
            return SqlHelperParameterCache.CloneParameters(originalParameters);
        }

        public static SqlParameter[] GetSpParameterSet(string connectionString, string spName)
        {
            return SqlHelperParameterCache.GetSpParameterSet(connectionString, spName, false);
        }

        public static SqlParameter[] GetSpParameterSet(string connectionString, string spName, bool includeReturnValueParameter)
        {
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            using (SqlConnection connection = new SqlConnection(connectionString))
                return SqlHelperParameterCache.GetSpParameterSetInternal(connection, spName, includeReturnValueParameter);
        }

        internal static SqlParameter[] GetSpParameterSet(SqlConnection connection, string spName)
        {
            return SqlHelperParameterCache.GetSpParameterSet(connection, spName, false);
        }

        internal static SqlParameter[] GetSpParameterSet(SqlConnection connection, string spName, bool includeReturnValueParameter)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            using (SqlConnection connection1 = (SqlConnection)((ICloneable)connection).Clone())
                return SqlHelperParameterCache.GetSpParameterSetInternal(connection1, spName, includeReturnValueParameter);
        }

        private static SqlParameter[] GetSpParameterSetInternal(SqlConnection connection, string spName, bool includeReturnValueParameter)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            string str = connection.ConnectionString + ":" + spName + (includeReturnValueParameter ? ":include ReturnValue Parameter" : "");
            SqlParameter[] originalParameters = SqlHelperParameterCache.paramCache[(object)str] as SqlParameter[];
            if (originalParameters == null)
            {
                SqlParameter[] sqlParameterArray = SqlHelperParameterCache.DiscoverSpParameterSet(connection, spName, includeReturnValueParameter);
                SqlHelperParameterCache.paramCache[(object)str] = (object)sqlParameterArray;
                originalParameters = sqlParameterArray;
            }
            return SqlHelperParameterCache.CloneParameters(originalParameters);
        }
    }
}