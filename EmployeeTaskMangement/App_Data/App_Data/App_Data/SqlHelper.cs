using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Xml;

/// <summary>
/// Summary description for SqlHelper
/// </summary>
 namespace DataTier
{
    public sealed class SqlHelper
    {
        public static string GetConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["aa"].ConnectionString;
            }
        }

        public static bool isValidConnection
        {
            get
            {
                return SqlHelper.CheckDatabaseConnectivity();
            }
        }

        private SqlHelper()
        {
        }

        private static void AttachParameters(SqlCommand command, SqlParameter[] commandParameters)
        {
            if (command == null)
                throw new ArgumentNullException("command");
            if (commandParameters == null)
                return;
            foreach (SqlParameter commandParameter in commandParameters)
            {
                if (commandParameter != null)
                {
                    if ((commandParameter.Direction == ParameterDirection.InputOutput || commandParameter.Direction == ParameterDirection.Input) && commandParameter.Value == null)
                        commandParameter.Value = (object)DBNull.Value;
                    command.Parameters.Add(commandParameter);
                }
            }
        }

        private static void AssignParameterValues(SqlParameter[] commandParameters, DataRow dataRow)
        {
            if (commandParameters == null || dataRow == null)
                return;
            int num = 0;
            foreach (SqlParameter commandParameter in commandParameters)
            {
                if (commandParameter.ParameterName == null || commandParameter.ParameterName.Length <= 1)
                    throw new Exception(string.Format("Please provide a valid parameter name on the parameter #{0}, the ParameterName property has the following value: '{1}'.", (object)num, (object)commandParameter.ParameterName));
                if (dataRow.Table.Columns.IndexOf(commandParameter.ParameterName.Substring(1)) != -1)
                    commandParameter.Value = dataRow[commandParameter.ParameterName.Substring(1)];
                ++num;
            }
        }

        private static void AssignParameterValues(SqlParameter[] commandParameters, object[] parameterValues)
        {
            if (commandParameters == null || parameterValues == null)
                return;
            if (commandParameters.Length != parameterValues.Length)
                throw new ArgumentException("Parameter count does not match Parameter Value count.");
            int index = 0;
            for (int length = commandParameters.Length; index < length; ++index)
            {
                if (parameterValues[index] is IDbDataParameter)
                {
                    IDbDataParameter parameterValue = (IDbDataParameter)parameterValues[index];
                    if (parameterValue.Value == null)
                        commandParameters[index].Value = (object)DBNull.Value;
                    else
                        commandParameters[index].Value = parameterValue.Value;
                }
                else if (parameterValues[index] == null)
                    commandParameters[index].Value = (object)DBNull.Value;
                else
                    commandParameters[index].Value = parameterValues[index];
            }
        }

        private static void PrepareCommand(SqlCommand command, SqlConnection connection, SqlTransaction transaction, CommandType commandType, string commandText, SqlParameter[] commandParameters, out bool mustCloseConnection)
        {
            if (command == null)
                throw new ArgumentNullException("command");
            if (commandText == null || commandText.Length == 0)
                throw new ArgumentNullException("commandText");
            if (connection.State != ConnectionState.Open)
            {
                mustCloseConnection = true;
                connection.Open();
            }
            else
                mustCloseConnection = false;
            command.Connection = connection;
            command.CommandText = commandText;
            command.CommandTimeout = 90;
            if (transaction != null)
            {
                if (transaction.Connection == null)
                    throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
                command.Transaction = transaction;
            }
            command.CommandType = commandType;
            if (commandParameters == null)
                return;
            SqlHelper.AttachParameters(command, commandParameters);
        }

        public static int ExecuteNonQuery(CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteNonQuery(commandType, commandText, (SqlParameter[])null);
        }

        public static int ExecuteNonQuery(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                return SqlHelper.ExecuteNonQuery(connection, commandType, commandText, commandParameters);
            }
        }

        public static int ExecuteNonQuery(string spName, params object[] parameterValues)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues != null && parameterValues.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connectionString, spName);
                SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
                return SqlHelper.ExecuteNonQuery(connectionString, new object[3]
                {
          (object) CommandType.StoredProcedure,
          (object) spName,
          (object) spParameterSet
                });
            }
            return SqlHelper.ExecuteNonQuery(connectionString, new object[2]
            {
        (object) CommandType.StoredProcedure,
        (object) spName
            });
        }

        public static int ExecuteNonQuery(SqlConnection connection, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteNonQuery(connection, commandType, commandText, (SqlParameter[])null);
        }

        public static int ExecuteNonQuery(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            SqlCommand command = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(command, connection, (SqlTransaction)null, commandType, commandText, commandParameters, out mustCloseConnection);
            int num = command.ExecuteNonQuery();
            command.Parameters.Clear();
            if (mustCloseConnection)
                connection.Close();
            return num;
        }

        public static int ExecuteNonQuery(SqlConnection connection, string spName, params object[] parameterValues)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static int ExecuteNonQuery(SqlTransaction transaction, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteNonQuery(transaction, commandType, commandText, (SqlParameter[])null);
        }

        public static int ExecuteNonQuery(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            SqlCommand command = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(command, transaction.Connection, transaction, commandType, commandText, commandParameters, out mustCloseConnection);
            int num = command.ExecuteNonQuery();
            command.Parameters.Clear();
            return num;
        }

        public static int ExecuteNonQuery(SqlTransaction transaction, string spName, params object[] parameterValues)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static DataSet ExecuteDataset(CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteDataset(commandType, commandText, (SqlParameter[])null);
        }

        public static DataSet ExecuteDataset(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                return SqlHelper.ExecuteDataset(connection, commandType, commandText, commandParameters);
            }
        }

        public static DataSet ExecuteDataset(string spName, params object[] parameterValues)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues != null && parameterValues.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connectionString, spName);
                SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
                return SqlHelper.ExecuteDataset(connectionString, new object[3]
                {
          (object) CommandType.StoredProcedure,
          (object) spName,
          (object) spParameterSet
                });
            }
            return SqlHelper.ExecuteDataset(connectionString, new object[2]
            {
        (object) CommandType.StoredProcedure,
        (object) spName
            });
        }

        public static DataSet ExecuteDataset(SqlConnection connection, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteDataset(connection, commandType, commandText, (SqlParameter[])null);
        }

        public static DataSet ExecuteDataset(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            SqlCommand sqlCommand = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(sqlCommand, connection, (SqlTransaction)null, commandType, commandText, commandParameters, out mustCloseConnection);
            using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
            {
                DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);
                sqlCommand.Parameters.Clear();
                if (mustCloseConnection)
                    connection.Close();
                return dataSet;
            }
        }

        public static DataSet ExecuteDataset(SqlConnection connection, string spName, params object[] parameterValues)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteDataset(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteDataset(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static DataSet ExecuteDataset(SqlTransaction transaction, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteDataset(transaction, commandType, commandText, (SqlParameter[])null);
        }

        public static DataSet ExecuteDataset(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            SqlCommand sqlCommand = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(sqlCommand, transaction.Connection, transaction, commandType, commandText, commandParameters, out mustCloseConnection);
            using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
            {
                DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);
                sqlCommand.Parameters.Clear();
                return dataSet;
            }
        }

        public static DataSet ExecuteDataset(SqlTransaction transaction, string spName, params object[] parameterValues)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteDataset(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteDataset(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static string ExecuteText(string cmd, string where_clause)
        {
            string str = "";
            SqlDataReader sqlDataReader = SqlHelper.ExecuteReader(CommandType.Text, cmd + " " + where_clause);
            if (sqlDataReader.Read())
                str = sqlDataReader.GetValue(0).ToString();
            return str;
        }

        private static SqlDataReader ExecuteReader(SqlConnection connection, SqlTransaction transaction, CommandType commandType, string commandText, SqlParameter[] commandParameters, SqlHelper.SqlConnectionOwnership connectionOwnership)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            bool mustCloseConnection = false;
            SqlCommand command = new SqlCommand();
            try
            {
                SqlHelper.PrepareCommand(command, connection, transaction, commandType, commandText, commandParameters, out mustCloseConnection);
                SqlDataReader sqlDataReader = connectionOwnership != SqlHelper.SqlConnectionOwnership.External ? command.ExecuteReader(CommandBehavior.CloseConnection) : command.ExecuteReader();
                bool flag = true;
                foreach (DbParameter parameter in (DbParameterCollection)command.Parameters)
                {
                    if (parameter.Direction != ParameterDirection.Input)
                        flag = false;
                }
                if (flag)
                    command.Parameters.Clear();
                return sqlDataReader;
            }
            catch
            {
                if (mustCloseConnection)
                    connection.Close();
                throw;
            }
        }

        public static SqlDataReader ExecuteReader(CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteReader(commandType, commandText, (SqlParameter[])null);
        }

        public static SqlDataReader ExecuteReader(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            SqlConnection connection = (SqlConnection)null;
            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();
                return SqlHelper.ExecuteReader(connection, (SqlTransaction)null, commandType, commandText, commandParameters, SqlHelper.SqlConnectionOwnership.Internal);
            }
            catch
            {
                if (connection != null)
                    connection.Close();
                throw;
            }
        }

        public static SqlDataReader ExecuteReader(string spName, params object[] parameterValues)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues != null && parameterValues.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connectionString, spName);
                SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
                return SqlHelper.ExecuteReader(connectionString, new object[3]
                {
          (object) CommandType.StoredProcedure,
          (object) spName,
          (object) spParameterSet
                });
            }
            return SqlHelper.ExecuteReader(connectionString, new object[2]
            {
        (object) CommandType.StoredProcedure,
        (object) spName
            });
        }

        public static SqlDataReader ExecuteReader(SqlConnection connection, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteReader(connection, commandType, commandText, (SqlParameter[])null);
        }

        public static SqlDataReader ExecuteReader(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            return SqlHelper.ExecuteReader(connection, (SqlTransaction)null, commandType, commandText, commandParameters, SqlHelper.SqlConnectionOwnership.External);
        }

        public static SqlDataReader ExecuteReader(SqlConnection connection, string spName, params object[] parameterValues)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteReader(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static SqlDataReader ExecuteReader(SqlTransaction transaction, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteReader(transaction, commandType, commandText, (SqlParameter[])null);
        }

        public static SqlDataReader ExecuteReader(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            return SqlHelper.ExecuteReader(transaction.Connection, transaction, commandType, commandText, commandParameters, SqlHelper.SqlConnectionOwnership.External);
        }

        public static SqlDataReader ExecuteReader(SqlTransaction transaction, string spName, params object[] parameterValues)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteReader(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static SqlDataReader ExecuteReader1(string sqlcmd)
        {
            SqlConnection connection = new SqlConnection(SqlHelper.GetConnectionString.ToString());
            SqlCommand sqlCommand = new SqlCommand(sqlcmd, connection);
            connection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
            if (sqlDataReader.Read())
                sqlDataReader.GetValue(0).ToString();
            connection.Close();
            sqlCommand.Dispose();
            return sqlDataReader;
        }

        public static object ExecuteScalar(CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteScalar(commandType, commandText, (SqlParameter[])null);
        }

        public static object ExecuteScalar(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                return SqlHelper.ExecuteScalar(connection, commandType, commandText, commandParameters);
            }
        }

        public static object ExecuteScalar(string spName, params object[] parameterValues)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues != null && parameterValues.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connectionString, spName);
                SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
                return SqlHelper.ExecuteScalar(connectionString, new object[3]
                {
          (object) CommandType.StoredProcedure,
          (object) spName,
          (object) spParameterSet
                });
            }
            return SqlHelper.ExecuteScalar(connectionString, new object[2]
            {
        (object) CommandType.StoredProcedure,
        (object) spName
            });
        }

        public static object ExecuteScalar(SqlConnection connection, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteScalar(connection, commandType, commandText, (SqlParameter[])null);
        }

        public static object ExecuteScalar(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            SqlCommand command = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(command, connection, (SqlTransaction)null, commandType, commandText, commandParameters, out mustCloseConnection);
            object obj = command.ExecuteScalar();
            command.Parameters.Clear();
            if (mustCloseConnection)
                connection.Close();
            return obj;
        }

        public static object ExecuteScalar(SqlConnection connection, string spName, params object[] parameterValues)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteScalar(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteScalar(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static object ExecuteScalar(SqlTransaction transaction, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteScalar(transaction, commandType, commandText, (SqlParameter[])null);
        }

        public static object ExecuteScalar(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            SqlCommand command = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(command, transaction.Connection, transaction, commandType, commandText, commandParameters, out mustCloseConnection);
            object obj = command.ExecuteScalar();
            command.Parameters.Clear();
            return obj;
        }

        public static object ExecuteScalar(SqlTransaction transaction, string spName, params object[] parameterValues)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteScalar(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteScalar(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static XmlReader ExecuteXmlReader(SqlConnection connection, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteXmlReader(connection, commandType, commandText, (SqlParameter[])null);
        }

        public static XmlReader ExecuteXmlReader(SqlConnection connection, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            bool mustCloseConnection = false;
            SqlCommand command = new SqlCommand();
            try
            {
                SqlHelper.PrepareCommand(command, connection, (SqlTransaction)null, commandType, commandText, commandParameters, out mustCloseConnection);
                XmlReader xmlReader = command.ExecuteXmlReader();
                command.Parameters.Clear();
                return xmlReader;
            }
            catch
            {
                if (mustCloseConnection)
                    connection.Close();
                throw;
            }
        }

        public static XmlReader ExecuteXmlReader(SqlConnection connection, string spName, params object[] parameterValues)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static XmlReader ExecuteXmlReader(SqlTransaction transaction, CommandType commandType, string commandText)
        {
            return SqlHelper.ExecuteXmlReader(transaction, commandType, commandText, (SqlParameter[])null);
        }

        public static XmlReader ExecuteXmlReader(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            SqlCommand command = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(command, transaction.Connection, transaction, commandType, commandText, commandParameters, out mustCloseConnection);
            XmlReader xmlReader = command.ExecuteXmlReader();
            command.Parameters.Clear();
            return xmlReader;
        }

        public static XmlReader ExecuteXmlReader(SqlTransaction transaction, string spName, params object[] parameterValues)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues == null || parameterValues.Length <= 0)
                return SqlHelper.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
            return SqlHelper.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static void FillDataset(CommandType commandType, string commandText, DataSet dataSet, string[] tableNames)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (dataSet == null)
                throw new ArgumentNullException("dataSet");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlHelper.FillDataset(connection, commandType, commandText, dataSet, tableNames);
            }
        }

        public static void FillDataset(CommandType commandType, string commandText, DataSet dataSet, string[] tableNames, params SqlParameter[] commandParameters)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (dataSet == null)
                throw new ArgumentNullException("dataSet");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlHelper.FillDataset(connection, commandType, commandText, dataSet, tableNames, commandParameters);
            }
        }

        public static void FillDataset(string spName, DataSet dataSet, string[] tableNames, params object[] parameterValues)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (dataSet == null)
                throw new ArgumentNullException("dataSet");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlHelper.FillDataset(connection, spName, dataSet, tableNames, parameterValues);
            }
        }

        public static void FillDataset(SqlConnection connection, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames)
        {
            SqlHelper.FillDataset(connection, commandType, commandText, dataSet, tableNames, (SqlParameter[])null);
        }

        public static void FillDataset(SqlConnection connection, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames, params SqlParameter[] commandParameters)
        {
            SqlHelper.FillDataset(connection, (SqlTransaction)null, commandType, commandText, dataSet, tableNames, commandParameters);
        }

        public static void FillDataset(SqlConnection connection, string spName, DataSet dataSet, string[] tableNames, params object[] parameterValues)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (dataSet == null)
                throw new ArgumentNullException("dataSet");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues != null && parameterValues.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
                SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
                SqlHelper.FillDataset(connection, CommandType.StoredProcedure, spName, dataSet, tableNames, spParameterSet);
            }
            else
                SqlHelper.FillDataset(connection, CommandType.StoredProcedure, spName, dataSet, tableNames);
        }

        public static void FillDataset(SqlTransaction transaction, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames)
        {
            SqlHelper.FillDataset(transaction, commandType, commandText, dataSet, tableNames, (SqlParameter[])null);
        }

        public static void FillDataset(SqlTransaction transaction, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames, params SqlParameter[] commandParameters)
        {
            SqlHelper.FillDataset(transaction.Connection, transaction, commandType, commandText, dataSet, tableNames, commandParameters);
        }

        public static void FillDataset(SqlTransaction transaction, string spName, DataSet dataSet, string[] tableNames, params object[] parameterValues)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (dataSet == null)
                throw new ArgumentNullException("dataSet");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues != null && parameterValues.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
                SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
                SqlHelper.FillDataset(transaction, CommandType.StoredProcedure, spName, dataSet, tableNames, spParameterSet);
            }
            else
                SqlHelper.FillDataset(transaction, CommandType.StoredProcedure, spName, dataSet, tableNames);
        }

        private static void FillDataset(SqlConnection connection, SqlTransaction transaction, CommandType commandType, string commandText, DataSet dataSet, string[] tableNames, params SqlParameter[] commandParameters)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (dataSet == null)
                throw new ArgumentNullException("dataSet");
            SqlCommand sqlCommand = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(sqlCommand, connection, transaction, commandType, commandText, commandParameters, out mustCloseConnection);
            using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
            {
                if (tableNames != null && tableNames.Length > 0)
                {
                    string sourceTable = "Table";
                    for (int index = 0; index < tableNames.Length; ++index)
                    {
                        if (tableNames[index] == null || tableNames[index].Length == 0)
                            throw new ArgumentException("The tableNames parameter must contain a list of tables, a value was provided as null or empty string.", "tableNames");
                        sqlDataAdapter.TableMappings.Add(sourceTable, tableNames[index]);
                        sourceTable += (index + 1).ToString();
                    }
                }
                sqlDataAdapter.Fill(dataSet);
                sqlCommand.Parameters.Clear();
            }
            if (!mustCloseConnection)
                return;
            connection.Close();
        }

        public static void FillDataTable(CommandType commandType, string commandText, DataTable dataTable)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (dataTable == null)
                throw new ArgumentNullException("dataTable");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlHelper.FillDataTable(connection, commandType, commandText, dataTable);
            }
        }

        public static void FillDataTable(CommandType commandType, string commandText, DataTable dataTable, params SqlParameter[] commandParameters)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (dataTable == null)
                throw new ArgumentNullException("dataTable");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlHelper.FillDataTable(connection, commandType, commandText, dataTable, commandParameters);
            }
        }

        public static void FillDataTable(string spName, DataTable dataTable, params object[] parameterValues)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (dataTable == null)
                throw new ArgumentNullException("dataTable");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlHelper.FillDataTable(connection, spName, dataTable, parameterValues);
            }
        }

        public static void FillDataTable(SqlConnection connection, CommandType commandType, string commandText, DataTable dataTable)
        {
            SqlHelper.FillDataTable(connection, commandType, commandText, dataTable, (SqlParameter[])null);
        }

        public static void FillDataTable(SqlConnection connection, CommandType commandType, string commandText, DataTable dataTable, params SqlParameter[] commandParameters)
        {
            SqlHelper.FillDataTable(connection, (SqlTransaction)null, commandType, commandText, dataTable, commandParameters);
        }

        public static void FillDataTable(SqlConnection connection, string spName, DataTable dataTable, params object[] parameterValues)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (dataTable == null)
                throw new ArgumentNullException("dataTable");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues != null && parameterValues.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
                SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
                SqlHelper.FillDataTable(connection, CommandType.StoredProcedure, spName, dataTable, spParameterSet);
            }
            else
                SqlHelper.FillDataTable(connection, CommandType.StoredProcedure, spName, dataTable);
        }

        public static void FillDataTable(SqlTransaction transaction, CommandType commandType, string commandText, DataTable dataTable)
        {
            SqlHelper.FillDataTable(transaction, commandType, commandText, dataTable, (SqlParameter[])null);
        }

        public static void FillDataTable(SqlTransaction transaction, CommandType commandType, string commandText, DataTable dataTable, params SqlParameter[] commandParameters)
        {
            SqlHelper.FillDataTable(transaction.Connection, transaction, commandType, commandText, dataTable, commandParameters);
        }

        public static void FillDataTable(SqlTransaction transaction, string spName, DataTable dataTable, params object[] parameterValues)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (dataTable == null)
                throw new ArgumentNullException("dataTable");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (parameterValues != null && parameterValues.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
                SqlHelper.AssignParameterValues(spParameterSet, parameterValues);
                SqlHelper.FillDataTable(transaction, CommandType.StoredProcedure, spName, dataTable, spParameterSet);
            }
            else
                SqlHelper.FillDataTable(transaction, CommandType.StoredProcedure, spName, dataTable);
        }

        private static void FillDataTable(SqlConnection connection, SqlTransaction transaction, CommandType commandType, string commandText, DataTable dataTable, params SqlParameter[] commandParameters)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (dataTable == null)
                throw new ArgumentNullException("dataTable");
            SqlCommand sqlCommand = new SqlCommand();
            bool mustCloseConnection = false;
            SqlHelper.PrepareCommand(sqlCommand, connection, transaction, commandType, commandText, commandParameters, out mustCloseConnection);
            using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
            {
                sqlDataAdapter.Fill(dataTable);
                sqlCommand.Parameters.Clear();
            }
            if (!mustCloseConnection)
                return;
            connection.Close();
        }

        public static void UpdateDataset(SqlCommand insertCommand, SqlCommand deleteCommand, SqlCommand updateCommand, DataSet dataSet, string tableName)
        {
            if (insertCommand == null)
                throw new ArgumentNullException("insertCommand");
            if (deleteCommand == null)
                throw new ArgumentNullException("deleteCommand");
            if (updateCommand == null)
                throw new ArgumentNullException("updateCommand");
            if (tableName == null || tableName.Length == 0)
                throw new ArgumentNullException("tableName");
            using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter())
            {
                sqlDataAdapter.UpdateCommand = updateCommand;
                sqlDataAdapter.InsertCommand = insertCommand;
                sqlDataAdapter.DeleteCommand = deleteCommand;
                sqlDataAdapter.Update(dataSet, tableName);
                dataSet.AcceptChanges();
            }
        }

        public static SqlCommand CreateCommand(SqlConnection connection, string spName, params string[] sourceColumns)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            SqlCommand command = new SqlCommand(spName, connection);
            command.CommandType = CommandType.StoredProcedure;
            if (sourceColumns != null && sourceColumns.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
                for (int index = 0; index < sourceColumns.Length; ++index)
                    spParameterSet[index].SourceColumn = sourceColumns[index];
                SqlHelper.AttachParameters(command, spParameterSet);
            }
            return command;
        }

        public static int ExecuteNonQueryTypedParams(string spName, DataRow dataRow)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow != null && dataRow.ItemArray.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connectionString, spName);
                SqlHelper.AssignParameterValues(spParameterSet, dataRow);
                return SqlHelper.ExecuteNonQuery(connectionString, new object[3]
                {
          (object) CommandType.StoredProcedure,
          (object) spName,
          (object) spParameterSet
                });
            }
            return SqlHelper.ExecuteNonQuery(connectionString, new object[2]
            {
        (object) CommandType.StoredProcedure,
        (object) spName
            });
        }

        public static int ExecuteNonQueryTypedParams(SqlConnection connection, string spName, DataRow dataRow)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteNonQuery(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static int ExecuteNonQueryTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteNonQuery(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static DataSet ExecuteDatasetTypedParams(string spName, DataRow dataRow)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow != null && dataRow.ItemArray.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connectionString, spName);
                SqlHelper.AssignParameterValues(spParameterSet, dataRow);
                return SqlHelper.ExecuteDataset(connectionString, new object[3]
                {
          (object) CommandType.StoredProcedure,
          (object) spName,
          (object) spParameterSet
                });
            }
            return SqlHelper.ExecuteDataset(connectionString, new object[2]
            {
        (object) CommandType.StoredProcedure,
        (object) spName
            });
        }

        public static DataSet ExecuteDatasetTypedParams(SqlConnection connection, string spName, DataRow dataRow)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteDataset(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteDataset(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static DataSet ExecuteDatasetTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteDataset(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteDataset(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static SqlDataReader ExecuteReaderTypedParams(string spName, DataRow dataRow)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow != null && dataRow.ItemArray.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connectionString, spName);
                SqlHelper.AssignParameterValues(spParameterSet, dataRow);
                return SqlHelper.ExecuteReader(connectionString, new object[3]
                {
          (object) CommandType.StoredProcedure,
          (object) spName,
          (object) spParameterSet
                });
            }
            return SqlHelper.ExecuteReader(connectionString, new object[2]
            {
        (object) CommandType.StoredProcedure,
        (object) spName
            });
        }

        public static SqlDataReader ExecuteReaderTypedParams(SqlConnection connection, string spName, DataRow dataRow)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteReader(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static SqlDataReader ExecuteReaderTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteReader(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static object ExecuteScalarTypedParams(string spName, DataRow dataRow)
        {
            string connectionString = SqlHelper.GetConnectionString;
            if (connectionString == null || connectionString.Length == 0)
                throw new ArgumentNullException("connectionString");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow != null && dataRow.ItemArray.Length > 0)
            {
                SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connectionString, spName);
                SqlHelper.AssignParameterValues(spParameterSet, dataRow);
                return SqlHelper.ExecuteScalar(connectionString, new object[3]
                {
          (object) CommandType.StoredProcedure,
          (object) spName,
          (object) spParameterSet
                });
            }
            return SqlHelper.ExecuteScalar(connectionString, new object[2]
            {
        (object) CommandType.StoredProcedure,
        (object) spName
            });
        }

        public static object ExecuteScalarTypedParams(SqlConnection connection, string spName, DataRow dataRow)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteScalar(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteScalar(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static object ExecuteScalarTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteScalar(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteScalar(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static bool if_Exist(string value, string column, string table, string wherecondition)
        {
            bool flag = false;
            SqlDataReader sqlDataReader = SqlHelper.ExecuteReader(CommandType.Text, "select case when " + column + " is null then 'None' else " + column + " end from " + table + " " + wherecondition + " and " + column + "='" + value + "' ");
            while (sqlDataReader.Read())
            {
                if (sqlDataReader.GetValue(0).ToString() != "None")
                    flag = true;
            }
            sqlDataReader.Close();
            sqlDataReader.Dispose();
            return flag;
        }

        public static XmlReader ExecuteXmlReaderTypedParams(SqlConnection connection, string spName, DataRow dataRow)
        {
            if (connection == null)
                throw new ArgumentNullException("connection");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteXmlReader(connection, CommandType.StoredProcedure, spName, spParameterSet);
        }

        public static XmlReader ExecuteXmlReaderTypedParams(SqlTransaction transaction, string spName, DataRow dataRow)
        {
            if (transaction == null)
                throw new ArgumentNullException("transaction");
            if (transaction != null && transaction.Connection == null)
                throw new ArgumentException("The transaction was rollbacked or commited, please provide an open transaction.", "transaction");
            if (spName == null || spName.Length == 0)
                throw new ArgumentNullException("spName");
            if (dataRow == null || dataRow.ItemArray.Length <= 0)
                return SqlHelper.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName);
            SqlParameter[] spParameterSet = SqlHelperParameterCache.GetSpParameterSet(transaction.Connection, spName);
            SqlHelper.AssignParameterValues(spParameterSet, dataRow);
            return SqlHelper.ExecuteXmlReader(transaction, CommandType.StoredProcedure, spName, spParameterSet);
        }

        private static bool CheckDatabaseConnectivity()
        {
            SqlConnection sqlConnection = new SqlConnection();
            try
            {
                sqlConnection.ConnectionString = SqlHelper.GetConnectionString;
                sqlConnection.Open();
                return Convert.ToBoolean("True");
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                return Convert.ToBoolean("False");
            }
            finally
            {
                sqlConnection.Close();
            }
        }

        private enum SqlConnectionOwnership
        {
            Internal,
            External,
        }
    }
}