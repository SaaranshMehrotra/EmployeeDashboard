using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeTaskMangement
{

    public partial class login : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=Employeetask;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {

           

        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblMessage.Text = "Please fill all fields!";
                return;
            }

            try
            {
                string query = @"
        SELECT UserId, Email, Role, name
        FROM Users
        WHERE Email = @Email AND Password = @Password";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    // ✅ Correct Session values
                    Session["UserId"] = dr["UserId"].ToString();
                    Session["Email"] = dr["Email"].ToString();
                    Session["Role"] = dr["Role"].ToString();
                    Session["Name"] = dr["name"].ToString();

                    // ✅ Redirect
                    Response.Redirect("dashboard.aspx");
                }
                else
                {
                    lblMessage.Text = "Invalid Email or Password!";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
            finally
            {
                con.Close();
            }
        }
    }
}
