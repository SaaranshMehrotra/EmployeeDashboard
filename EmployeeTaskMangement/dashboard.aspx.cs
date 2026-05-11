using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace EmployeeTaskMangement
{
    public partial class dashboard : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=Employeetask;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Email"] == null || Session["Role"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            string role = Session["Role"].ToString();
            string userId = Session["UserId"].ToString(); // ✅ correct

            if (role == "Admin")
            {
                divadmin.Visible = true;
                divcomplete.Visible = true;
                divpending.Visible = true;
                divprogress.Visible = true;
                divAllview.Visible = true;
               
                divDR.Visible = true;

            }
               

            else if (role == "Staff")
            {
                divadmin.Visible = false; 
                divstaff.Visible = true;
                divcomplete.Visible = true;
                divpending.Visible = true;
                divprogress.Visible = true;
                divAllview.Visible = false;
                divstaff.Visible = false;
            }

            else
            {
                Session.Clear();
                Response.Redirect("login.aspx");
                return;
            }

            if (!IsPostBack)
                LoadCounts(role, userId); // ✅ pass UserId
        }
        private void LoadCounts(string role, string userId)
        {
            string query = @"
            SELECT 
            COUNT(*) AS Total,
            SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS Pending,
            SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS Completed,
            SUM(CASE WHEN Status = 'In Progress' THEN 1 ELSE 0 END) AS InProgress
            FROM Tasks
            WHERE (@Role = 'Admin' OR UserId = @UserId)";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(userId));

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    int total = dr["Total"] != DBNull.Value ? Convert.ToInt32(dr["Total"]) : 0;
                    int pending = dr["Pending"] != DBNull.Value ? Convert.ToInt32(dr["Pending"]) : 0;
                    int completed = dr["Completed"] != DBNull.Value ? Convert.ToInt32(dr["Completed"]) : 0;
                    int inProgress = dr["InProgress"] != DBNull.Value ? Convert.ToInt32(dr["InProgress"]) : 0;

                    // ✅ Percent calculate
                    int maxTasks = 10;

                    int pPending = (pending * 100) / maxTasks;
                    int pCompleted = (completed * 100) / maxTasks;
                    int pInProgress = (inProgress * 100) / maxTasks;

                    // ✅ Store updated values
                    ViewState["pPending"] = pPending;
                    ViewState["pCompleted"] = pCompleted;
                    ViewState["pInProgress"] = pInProgress;


                    lblTotal.Text = dr["Total"].ToString();        // Admin view
                    lblMyTasks.Text = dr["Total"].ToString();      // Staff view

                    lblPending.Text = dr["Pending"].ToString();
                    lblCompleted.Text = dr["Completed"].ToString();
                    lblInProgress.Text = dr["InProgress"].ToString();
                }

                con.Close();
            }
        }
    }
}
