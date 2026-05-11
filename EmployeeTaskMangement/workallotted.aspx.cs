using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeTaskMangement
{
    public partial class workallotted : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=Employeetask;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔒 Session Guard
            if (Session["UserId"] == null || Session["Role"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            string role = Session["Role"].ToString();
            string userId = Session["UserId"].ToString();

            if (!IsPostBack)
            {
                BindEmployees();
                LoadTasks(role, userId);

                // ✅ EDIT FIX
                if (Request.QueryString["Id"] != null)
                {
                    int id = Convert.ToInt32(Request.QueryString["Id"]);
                    LoadData(id);
                }
            }
        }


        private void LoadTasks(string role, string userId)
        {
            string query = @"
              SELECT 
              t.Id,
              t.Client,
              u.name AS AssignedTo,
              t.WorkType,
              t.Status,
              t.WorkAllotted,
              t.EstimatedTimeMinutes,
              t.EstimatedReviewTimeMinutes,
              t.Priority,
              t.Deadline,
              t.WorkDescription,
              t.Remark,
              t.created_date
              FROM Tasks t
             INNER JOIN Users u ON t.UserId = u.UserId
             WHERE (@Role = 'Admin' OR t.UserId = @UserId)
             ORDER BY t.Deadline ASC";

            SqlCommand cmd = new SqlCommand(query, con);

            // Parameters
            cmd.Parameters.AddWithValue("@Role", role);
            cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(userId));

            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();

            rptTasks.DataSource = dt;
            rptTasks.DataBind();
        }

        private void LoadData(int id)
        {
            string query = "SELECT * FROM Tasks WHERE Id = @Id";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];

                hfId.Value = dr["Id"].ToString();
                txtClient.Text = dr["Client"].ToString();
                ddlWorkType.SelectedValue = dr["WorkType"].ToString();
                ddlStatus.SelectedValue = dr["Status"].ToString();
                ddlPriority.SelectedValue = dr["Priority"].ToString();

                txtEstimatedTimeMinutes.Text = dr["EstimatedTimeMinutes"].ToString();

                // ⚠️ Ye column tumhare table me hai ya nahi check karo
                if (dt.Columns.Contains("EstimatedReviewTimeMinutes"))
                    txtEstimatedReviewTimeMinutes.Text = dr["EstimatedReviewTimeMinutes"].ToString();

                txtDescription.Text = dr["WorkDescription"].ToString();

                // ✅ FIX: StaffId → UserId
                ddlEmployee.SelectedValue = dr["UserId"].ToString();

                // Date handling safe
                txtDateAllotted.Text = dr["WorkAllotted"] == DBNull.Value ? "" :
                    Convert.ToDateTime(dr["WorkAllotted"]).ToString("yyyy-MM-dd");

                txtDeadline.Text = dr["Deadline"] == DBNull.Value ? "" :
                    Convert.ToDateTime(dr["Deadline"]).ToString("yyyy-MM-dd");

                txtremark.Text = dr["Remark"].ToString();

                btnSubmit.Text = "Update";
            }
        }
        private void BindEmployees()
        {
            SqlCommand cmd = new SqlCommand("SELECT UserId, name FROM Users WHERE Role = 'Staff'", con);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            ddlEmployee.DataSource = dr;
            ddlEmployee.DataTextField = "name";     // display name
            ddlEmployee.DataValueField = "UserId";  // actual value
            ddlEmployee.DataBind();

            con.Close();

            ddlEmployee.Items.Insert(0, new ListItem("-- Select Staff --", "0"));
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string role = Session["Role"].ToString();
            int userId = Convert.ToInt32(ddlEmployee.SelectedValue); // ✅ correct

            string query;

            if (string.IsNullOrEmpty(hfId.Value))
            {
                // ✅ INSERT
                query = @"INSERT INTO Tasks 
        (Client, UserId, Deadline, Status, Priority, WorkType, WorkAllotted, 
         EstimatedTimeMinutes, EstimatedReviewTimeMinutes, WorkDescription, Remark) 
        VALUES 
        (@Client, @UserId, @Deadline, @Status, @Priority, @WorkType, @WorkAllotted, 
         @EstimatedTimeMinutes, @EstimatedReviewTimeMinutes, @WorkDescription, @Remark)";
            }
            else
            {
                // ✅ UPDATE
                query = @"UPDATE Tasks SET
            Client = @Client,
            UserId = @UserId,
            Deadline = @Deadline,
            Status = @Status,
            Priority = @Priority,
            WorkType = @WorkType,
            WorkAllotted = @WorkAllotted,
            EstimatedTimeMinutes = @EstimatedTimeMinutes,
            EstimatedReviewTimeMinutes = @EstimatedReviewTimeMinutes,
            WorkDescription = @WorkDescription,
            Remark = @Remark
        WHERE Id = @Id";
            }

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Client", txtClient.Text.Trim());
            cmd.Parameters.AddWithValue("@UserId", userId); // ✅ fixed
            cmd.Parameters.AddWithValue("@Deadline", txtDeadline.Text);
            cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
            cmd.Parameters.AddWithValue("@Priority", ddlPriority.SelectedValue);
            cmd.Parameters.AddWithValue("@WorkType", ddlWorkType.SelectedValue);
            cmd.Parameters.AddWithValue("@WorkAllotted", txtDateAllotted.Text);

            int estTime = 0, reviewTime = 0;
            int.TryParse(txtEstimatedTimeMinutes.Text, out estTime);
            int.TryParse(txtEstimatedReviewTimeMinutes.Text, out reviewTime);

            cmd.Parameters.AddWithValue("@EstimatedTimeMinutes", estTime);
            cmd.Parameters.AddWithValue("@EstimatedReviewTimeMinutes", reviewTime);
            cmd.Parameters.AddWithValue("@WorkDescription", txtDescription.Text.Trim());
            cmd.Parameters.AddWithValue("@Remark", txtremark.Text.Trim());

            if (!string.IsNullOrEmpty(hfId.Value))
                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(hfId.Value)); // ✅ correct

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            // ✅ Reset form
            hfId.Value = "";
            txtClient.Text = "";
            txtDescription.Text = "";
            txtremark.Text = "";
            txtDateAllotted.Text = "";
            txtDeadline.Text = "";
            txtEstimatedTimeMinutes.Text = "";
            txtEstimatedReviewTimeMinutes.Text = "";
            ddlStatus.SelectedIndex = 0;
            ddlPriority.SelectedIndex = 0;
            ddlWorkType.SelectedIndex = 0;
            ddlEmployee.SelectedIndex = 0;
            btnSubmit.Text = "Save";

            // ✅ Reload
            LoadTasks(role, Session["UserId"].ToString());

            Response.Write("<script>alert('Saved Successfully!');</script>");
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(((LinkButton)sender).CommandArgument);

            Response.Redirect("WorkAllotted.aspx?Id=" + id);
        }
    }
}