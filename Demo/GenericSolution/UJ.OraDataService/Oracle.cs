using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Text;

namespace UJ.OraDataService
{
    class Oracle
    {

        private OracleCommand cmd = new OracleCommand();
        public String QueryString = "";




        public Oracle()
        {
            cmd.Connection = new OracleConnection();
            cmd.CommandTimeout = 0;
        }

        public Oracle ConnectionString(string connectionstring)
        {
            Oracle instance = new Oracle();
            instance.cmd.Connection.ConnectionString = connectionstring;
            return instance;
        }



        public Oracle Text(string query)
        {
            this.cmd.Parameters.Clear();
            this.cmd.CommandText = query;
            this.cmd.CommandType = CommandType.Text;
            return this;
        }



        public Oracle StoredProcedure(string query)
        {

            this.cmd.Parameters.Clear();
            this.cmd.CommandText = query;
            this.cmd.CommandType = CommandType.StoredProcedure;
            return this;
        }







        // OVERLOAD 1 FOR ADDING PARAMETERS
        public Oracle AddParameter(string parameterName, object value)
        {
            if (value == null)
                value = DBNull.Value;

            cmd.Parameters.AddWithValue(parameterName, value);
            return this;
        }


        // OVERLOAD 2 FOR ADDING PARAMETERS
        public Oracle AddParameter(string parameterName, SqlDbType dbType, object value)
        {
            OracleParameter parameter = new OracleParameter(parameterName, dbType) { Value = value };
            cmd.Parameters.Add(parameter);
            return this;
        }


        // OVERLOAD 3 FOR ADDING PARAMETERS

        public Oracle AddParameter(string parameterName, OracleType dbType, int size, string value)
        {
            if (value.Length > size)
            {
                throw new ArgumentException(
             string.Concat(size, " Bytes expected for parameter - ",
              parameterName, " but ", value.Length, " Bytes given"), parameterName);
            }

            OracleParameter parameter = new OracleParameter(parameterName, dbType, size) { Value = value };

            cmd.Parameters.Add(parameter);
            return this;
        }



        public Oracle OutParameter(string parameterName, OracleType dbType, int size, ref OracleParameter value)
        {
            OracleParameter parameter = new OracleParameter(parameterName, dbType, size);
            parameter.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(parameter);
            value = parameter;
            return this;
        }


        // METHOD RETURNS A DATATABLE(overload 1)
        public DataTable Query()
        {
            DataTable dt = new DataTable { TableName = "HappyTable" };

            if (!String.IsNullOrEmpty(this.QueryString))
            {
                this.cmd.CommandText = this.QueryString;
            }

            try
            {
                cmd.Connection.Open();
                using (OracleDataAdapter sqlDataAdapter = new OracleDataAdapter(cmd))
                {
                    sqlDataAdapter.Fill(dt);
                }
            }
            finally
            {
                if (cmd.Connection.State != ConnectionState.Closed)
                {
                    cmd.Connection.Close();
                }
            }
            return dt;
        }

        // METHOD RETURNS A DATATABLE(overload 2) 

        public DataTable Query(string DataTableName)
        {
            DataTable dt = new DataTable { TableName = DataTableName };

            if (!String.IsNullOrEmpty(this.QueryString))
            {
                this.cmd.CommandText = this.QueryString;
            }

            try
            {
                cmd.Connection.Open();
                using (OracleDataAdapter sqlDataAdapter = new OracleDataAdapter(cmd))
                {
                    sqlDataAdapter.Fill(dt);
                }
            }
            finally
            {
                if (cmd.Connection.State != ConnectionState.Closed)
                {
                    cmd.Connection.Close();
                }
            }
            return dt;
        }



        // METHOD RETURNS AN INTEGER (the rows affected)

        public int NonQuery()
        {
            if (!String.IsNullOrEmpty(this.QueryString))
            {
                this.cmd.CommandText = this.QueryString;
            }

            try
            {
                if (cmd.Connection.State != ConnectionState.Open)
                    cmd.Connection.Open();
                return cmd.ExecuteNonQuery();
            }
            finally
            {
                if (cmd.Transaction == null)
                {
                    if (cmd.Connection.State != ConnectionState.Closed)
                    {
                        cmd.Connection.Close();
                    }
                }
            }
        }



        // METHOD RETURNS A SCALAR VALUE

        public object Scalar()
        {
            if (!String.IsNullOrEmpty(this.QueryString))
            {
                this.cmd.CommandText = this.QueryString;
            }

            try
            {
                if (cmd.Transaction == null)
                {
                    cmd.Connection.Open();
                }
                return cmd.ExecuteScalar();
            }
            finally
            {
                if (cmd.Transaction == null)
                {
                    if (cmd.Connection.State != ConnectionState.Closed)
                    {
                        cmd.Connection.Close();
                    }
                }
            }
        }



        //THE DESTRUCTOR
        ~Oracle()
        {
            if (cmd.Transaction != null)
            {
                cmd.Transaction.Rollback();
            }

            if (cmd.Connection.State != System.Data.ConnectionState.Closed)
            {
                cmd.Connection.Close();
            }

        }



    }

}

