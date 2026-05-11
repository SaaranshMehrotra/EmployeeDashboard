using DataTier;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI.WebControls;
using System.Threading.Tasks;

/// <summary>
/// Summary description for BusinessLogic 
/// </summary>
public static class BusinessLogic
{


    public static DataTable getDataTable(string cmd)
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["aa"].ToString());
        SqlDataAdapter ad = new SqlDataAdapter(cmd, con);
        DataTable dt = new DataTable();
        ad.Fill(dt);
        return dt;

    }

    public static DataTable getDataTable1(string cmd)
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["aa"].ToString());
        SqlDataAdapter ad = new SqlDataAdapter(cmd, con);
        DataTable dt1 = new DataTable();
        ad.Fill(dt1);
        return dt1;

    }

    public static void BindGrid(object gridView1, string v)
    {
        throw new NotImplementedException();
    }

    public static void bindDList(object ddlvender, string v1, string v2, string v3, bool v4)
    {
        throw new NotImplementedException();
    }

    public static void BindGrid(GridView gridView1, string v1, object fa, object p, string v2)
    {
        throw new NotImplementedException();
    }

    public static void execquery(object p)
    {
        throw new NotImplementedException();
    }

    public static void BindGrid(GridView gridView1)
    {
        throw new NotImplementedException();
    }

    public static DataTable GetRecord(object p)
    {
        throw new NotImplementedException();
    }

    public static DataTable GetRecord(string query)
    {
        SqlConnection con = new SqlConnection(SqlHelper.GetConnectionString.ToString());
        if (con.State == ConnectionState.Open)
        {
            con.Close();
        }
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(query, con);




        da.Fill(dt);
        return dt;
    }

    public static DataSet getDataSet(string cmd)
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["aa"].ToString());
        SqlDataAdapter ad = new SqlDataAdapter(cmd, con);
        DataSet dt = new DataSet();
        ad.Fill(dt);
        return dt;

    }

    public static DataTable getDataTable(object p)
    {
        throw new NotImplementedException();
    }

    public static int execquery(string query)
    {
        int result = 0;
        SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["aa"].ToString());
        try
        {
            SqlCommand sqlCommand = new SqlCommand(query, connection);
            connection.Open();
            sqlCommand.CommandTimeout = 100000;
            result = sqlCommand.ExecuteNonQuery();
            sqlCommand.Dispose();
        }
        catch (Exception ex)
        {

        }
        finally
        {
            connection.Close();
        }
        return result;
    }

    public static void bindDList_dataset(DropDownList dlist, DataTable dt, string datatext, string datavalue)
    {

        dlist.DataSource = dt;
        dlist.DataTextField = datatext;
        dlist.DataValueField = datavalue;
        dlist.DataBind();
        dlist.Items.Insert(0, new ListItem("<--Select-->", "0"));
    }



    public static void BindDataList(DataList DL, string Str)
    {
        DataSet dataSet = new DataSet();
        //  SqlHelper.FillDataset(CommandType.Text, Str, dataSet, new string[1]
        //  {
        //"Table"
        //  });
        dataSet = Getdataset(Str);
        DL.DataSource = (object)dataSet;
        DL.DataBind();
        dataSet.Clear();
    }

    internal static Task execqueryAsync(string v)
    {
        throw new NotImplementedException();
    }

    public static int exeqrydatatable(string proc, DataTable dt)
    {
        int result = 0;
        SqlConnection connection = new SqlConnection(SqlHelper.GetConnectionString.ToString());
        try
        {
            SqlCommand sqlCommand = new SqlCommand(proc, connection);
            connection.Open();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@details", dt);
            result = sqlCommand.ExecuteNonQuery();
            //SqlDataReader dr = sqlCommand.ExecuteReader();
            //if (dr.Read())
            //{
            //    string asmsg = (string)dr["asmsg"];
            //}
            sqlCommand.Dispose();






        }
        catch (Exception)
        {
            connection.Close();
        }
        finally
        {
            connection.Close();
        }
        return result;
    }

    public static void chklist(CheckBoxList checkBoxList1, string v1, bool v2)
    {
        throw new NotImplementedException();
    }

    public static void chklist(CheckBoxList checkBoxList1, string v1, string v2, string v3, bool v4)
    {
        throw new NotImplementedException();
    }


    public static bool SendSMS(string sms, string mobile)
    {
        bool flag = false;


        return flag;
    }

    public static void bindDList(DropDownList dlist, string table, string datavale, string datatext)
    {
        //DataSet dataSet1 = new DataSet();
        //DataSet dataSet2 = SqlHelper.ExecuteDataset(CommandType.Text, "select  " + datavale + "," + datatext + " from " + table);
        DataSet dataSet2 = Getdataset("select  " + datavale + "," + datatext + " from " + table);
        dlist.DataSource = (object)dataSet2;
        dlist.DataTextField = datatext;
        dlist.DataValueField = datavale;
        dlist.DataBind();
        //dlist.DataBind();
        dataSet2.Clear();
        dlist.Items.Insert(0, new ListItem("<-select->", "0"));
    }



    public static void bindDList1(DropDownList dlist, string cmd, string datatext, string datavalue)
    {
        // DataSet dataSet1 = new DataSet();
        // DataSet dataSet2 = SqlHelper.ExecuteDataset(CommandType.Text, cmd);

        DataSet dataSet2 = Getdataset(cmd);
        dlist.DataSource = (object)dataSet2;
        dlist.DataTextField = datatext;
        dlist.DataValueField = datavalue;
        dlist.DataBind();
        dataSet2.Clear();
        dlist.Items.Insert(0, new ListItem("<Select All>", "0"));
    }

    public static void BindListBox(ListBox dlist, string cmd, string datavale, string datatext)
    {
        DataSet dataSet1 = new DataSet();
        // DataSet dataSet2 = SqlHelper.ExecuteDataset(CommandType.Text, "select  " + datavale + "," + datatext + " from " + table);

        DataSet dataSet2 = Getdataset(cmd);
        dlist.DataSource = (object)dataSet2;
        dlist.DataTextField = datatext;
        dlist.DataValueField = datavale;
        dlist.DataBind();
        // dlist.DataBind();
        dataSet2.Clear();
    }

    public static void bindDList(DropDownList dlist, string cmd, string datatext, string datavalue, bool b)
    {
        // DataSet dataSet1 = new DataSet();
        //  DataSet dataSet2 = SqlHelper.ExecuteDataset(CommandType.Text, cmd);

        DataSet dataSet2 = Getdataset(cmd);
        dlist.DataSource = (object)dataSet2;
        dlist.DataTextField = datatext;
        dlist.DataValueField = datavalue;

        dlist.DataBind();
        //dlist.DataBind();
        dataSet2.Clear();
        dlist.Items.Insert(0, new ListItem("<-select->", "0"));
    }


    public static void bindDList2(DropDownList dlist, string cmd, string datatext, string datavalue, bool b)
    {
        // DataSet dataSet1 = new DataSet();
        //  DataSet dataSet2 = SqlHelper.ExecuteDataset(CommandType.Text, cmd);

        DataSet dataSet2 = Getdataset(cmd);
        dlist.DataSource = (object)dataSet2;
        dlist.DataTextField = datatext;
        dlist.DataValueField = datavalue;

        dlist.DataBind();
        //dlist.DataBind();
        dataSet2.Clear();
        dlist.Items.Insert(0, new ListItem("<-select->", ""));
    }



    public static void BindCheckBoxList(CheckBoxList chklist, string cmd, string datatext, string datavalue)
    {
        // DataSet dataSet1 = new DataSet();
        // DataSet dataSet2 = SqlHelper.ExecuteDataset(CommandType.Text, cmd);
        DataSet dataSet2 = Getdataset(cmd);
        chklist.DataSource = (object)dataSet2;
        chklist.DataTextField = datatext;
        chklist.DataValueField = datavalue;
        chklist.DataBind();
        //chklist.DataBind();
        dataSet2.Clear();
    }

    public static void BindRadiobuttonList(RadioButtonList rllist, string cmd, string datatext, string datavalue)
    {
        // DataSet dataSet1 = new DataSet();
        //DataSet dataSet2 = SqlHelper.ExecuteDataset(CommandType.Text, cmd);
        DataSet dataSet2 = Getdataset(cmd);
        rllist.DataSource = (object)dataSet2;
        rllist.DataTextField = datatext;
        rllist.DataValueField = datavalue;
        //rllist.DataBind();
        rllist.DataBind();
        dataSet2.Clear();
    }

    public static string GetRandomNum(int num)
    {
        string str = "";
        SqlConnection connection = new SqlConnection(SqlHelper.GetConnectionString.ToString());
        SqlCommand sqlCommand = new SqlCommand("select (round(rand()*(" + (object)num + "),(0)))", connection);
        connection.Open();
        SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
        if (sqlDataReader.Read())
            str = sqlDataReader.GetValue(0).ToString();
        connection.Close();
        sqlCommand.Dispose();
        return str;
    }

    public static void bindDList(DropDownList dlist, string table, string datavale, string datatext, string whereclause)
    {
        //DataSet dataSet1 = new DataSet();
        // DataSet dataSet2 = SqlHelper.ExecuteDataset(CommandType.Text, "select  " + datavale + "," + datatext + " from " + table + " " + whereclause);

        DataSet dataSet2 = Getdataset("select  " + datavale + "," + datatext + " from " + table + " " + whereclause);
        dlist.DataSource = (object)dataSet2;
        dlist.DataTextField = datatext;
        dlist.DataValueField = datavale;
        dlist.DataBind();
        // dlist.DataBind();
        dataSet2.Clear();
        dlist.Items.Insert(0, new ListItem("<-select->", "0"));
    }




    public static void BindYr(DropDownList ddl)
    {
        for (int index = 1950; index <= DateTime.Now.Year + 1; ++index)
            ddl.Items.Add(index.ToString());
        ddl.SelectedValue = DateTime.Now.Year.ToString();
    }

    
    public static void buildListDay(int mois, int year, DropDownList ddlDay)
    {
        ddlDay.Items.Clear();
        string empty = string.Empty;
        int month = mois;
        string str = DateTime.DaysInMonth(year, month).ToString();
        for (int index = 1; index <= Convert.ToInt32(str); ++index)
            ddlDay.Items.Add(new ListItem(index.ToString(), index.ToString()));
        int day = DateTime.Now.Day;
        try
        {
            ddlDay.SelectedValue = day.ToString();
        }
        catch
        {
        }
    }

    public static void BindGrid(GridView GV, string Str)

    {
      
        DataSet dataSet = Getdataset(Str);
        GV.DataSource = (object)dataSet;
        GV.DataBind();
        dataSet.Clear();
    }

    public static void BindGrid(GridView GV, string Str, string whereclause)
    {
       
        DataSet dataSet = Getdataset(Str + " " + whereclause);
        GV.DataSource = (object)dataSet;
        GV.DataBind();
        dataSet.Clear();
    }



    
    public static void BindRepeater(Repeater R, string Strr)
    {
        DataSet dataSet = new DataSet();

        dataSet = Getdataset(Strr);
        R.DataSource = (object)dataSet;
        R.DataBind();
        dataSet.Clear();
    }
    public static DataTable ExcecuteProcedure(string ProcedureName, object[] ParameterList)
    {
        string s = "";
        string query = "";
        int i = 0;
        if (ParameterList != null)
        {
            if (ParameterList.Count() > 0)
            {
                foreach (var item in ParameterList)
                {
                    Type data = item.GetType();
                    if (i == 0)
                    {
                        s = data.FullName == "System.String" || data.FullName == "System.DateTime" ? "'" + item.ToString() + "'" : item.ToString();
                        i = i + 1;
                    }
                    else
                    {
                        s = s + "," + (data.FullName == "System.String" || data.FullName == "System.DateTime" ? "'" + item.ToString() + "'" : item.ToString());
                        i = i + 1;
                    }

                }
            }
        }
        if (ParameterList != null)
        {
            if (ParameterList.Count() > 0)
            {
                query = "exec " + ProcedureName + " " + s;
            }
            else
            {
                query = "exec " + ProcedureName;
            }
        }
        else
        {
            query = "exec " + ProcedureName;
        }


        return GetRecord(query);
    }


    public static DataSet Getdataset(string query)
    {
        SqlConnection con = new SqlConnection(SqlHelper.GetConnectionString.ToString());
        if (con.State == ConnectionState.Open)
        {
            con.Close();
        }

        DataSet dt = new DataSet();
        SqlDataAdapter da = new SqlDataAdapter(query, con);

        da.Fill(dt);

        return dt;
    }

   
   
}


