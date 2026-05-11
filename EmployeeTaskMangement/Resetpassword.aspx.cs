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
    public partial class Resetpassword : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=Employeetask;Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            
                string query = "UPDATE Users SET Password=@Password WHERE Email=@Email";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());

                con.Open();

                int rows = cmd.ExecuteNonQuery();

                con.Close();

                if (rows > 0)
                {
                    ScriptManager.RegisterStartupScript(this,
                        GetType(),
                        "success",

                        "Swal.fire({icon:'success',title:'Success!',text:'Password Reset Successfully'});",

                        true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this,
                        GetType(),
                        "error",

                        "Swal.fire({icon:'error',title:'Error!',text:'Email Not Found'});",

                        true);
                }
            
        }
    }
}
