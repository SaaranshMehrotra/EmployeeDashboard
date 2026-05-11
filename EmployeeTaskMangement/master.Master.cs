using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EmployeeTaskMangement
{
    public partial class master : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Session["Email"] == null)
            //{
            //    Response.Redirect("login.aspx");
            //    return;
            //}
            //if (!IsPostBack)
            //{
            //    string role = Session["Role"]?.ToString();

            //    if (role == "Staff")
            //    {
            //        // Staff ko sirf workallotted dikhana hai
            //        menuDashboard.Visible = false;
            //        menuMaster.Visible = false;


            //    }
            //    string currentPage = System.IO.Path.GetFileName(Request.Path);

            //    if (role == "Staff" && currentPage != "workallotted.aspx")
            //    {
            //        Response.Redirect("workallotted.aspx");
            //    }

            //}
            if (Session["UserId"] == null || Session["Email"] == null || Session["Role"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            // 🎯 Get values
            string userId = Session["UserId"].ToString();
            string email = Session["Email"].ToString();
            string role = Session["Role"].ToString();

            // 🧠 Role based condition
            if (role == "Admin")
            {

                menuMaster.Visible = true;
                menuDashboard.Visible = true;
                audittrail.Visible = true;
            }
            else if (role == "Staff")
            {

                menuMaster.Visible = false;
                menuDashboard.Visible = false;
                workallottedItem.Visible = true;
                audittrail.Visible = false ;
            }
            else
            {
                // Unknown role -> logout
                Session.Clear();
                Response.Redirect("login.aspx");
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}