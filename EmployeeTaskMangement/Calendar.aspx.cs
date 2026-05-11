using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeTaskMangement
{


    public partial class Calendar : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        [WebMethod] 
      
        public static List<object> GetEvents()
        {
            List<object> events = new List<object>();

            SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=Employeetask;Integrated Security=True");




            string query = @"SELECT
                        Id,
                        Client,
                        Deadline,
                        Status,
                        Priority
                        FROM Tasks";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                string color = "blue";

                string priority = dr["Priority"].ToString();

                // Priority Wise Color
                if (priority == "High")
                {
                    color = "#dc3545"; // Red
                }
                else if (priority == "Medium")
                {
                    color = "#f59e0b"; // Orange
                }
                else if (priority == "Low")
                {
                    color = "#198754"; // Green
                }

                // Deadline NULL check
                if (dr["Deadline"] != DBNull.Value)
                    {
                        try
                        {
                            DateTime dt = Convert.ToDateTime(dr["Deadline"]);

                            events.Add(new
                            {
                                id = dr["Id"].ToString(),

                                title = dr["Client"].ToString(),

                                start = dt.ToString("yyyy-MM-dd"),

                                color = color,

                                status = dr["Status"].ToString(),

                                priority = priority

                            });
                        }
                        catch
                        {

                        }
                    }
                }

                con.Close();
            return events;
        }

           
        
    }
}
