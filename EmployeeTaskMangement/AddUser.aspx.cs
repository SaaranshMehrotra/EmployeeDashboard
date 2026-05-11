using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeTaskMangement
{
    public partial class AddUser : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=Employeetask;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
           
            string query = "INSERT INTO Users (Name, Email, Password) VALUES (@Name, @Email, @Password)";

            SqlCommand cmd = new SqlCommand(query, con);
                
                 cmd.Parameters.AddWithValue("@Name", txtname.Text.Trim());
                 cmd.Parameters.AddWithValue("@Email", txtemail.Text.Trim());
                 cmd.Parameters.AddWithValue("@Password", txtpassword.Text.Trim());

                 con.Open();
                 cmd.ExecuteNonQuery();
                 con.Close();
                
            

            // Clear Textboxes
            txtname.Text = "";
            txtemail.Text = "";
            txtpassword.Text = "";

            // Success Message
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('User Added Successfully');", true);
        }
    }
    
}